-- =====================================================================
-- HelpDesk Service Request Tracker - MySQL Schema & Seed Script
-- Database: srt (MySQL 8.0+)
-- =====================================================================

CREATE DATABASE IF NOT EXISTS `srt`
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE `srt`;

-- Drop tables in reverse FK dependency order (optional clean reset)
-- DROP TABLE IF EXISTS `requeststatushistory`;
-- DROP TABLE IF EXISTS `servicerequests`;
-- DROP TABLE IF EXISTS `categories`;

-- ---------------------------------------------------------------------
-- 1. Lookup Table: categories
-- ---------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `categories` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `name` VARCHAR(100) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `name_UNIQUE` (`name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- 2. Core Ticket Table: servicerequests
-- ---------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `servicerequests` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `referenceCode` VARCHAR(20) NOT NULL,
  `requesterName` VARCHAR(100) NOT NULL,
  `requesterEmail` VARCHAR(150) NOT NULL,
  `Categories_id` INT NOT NULL,
  `title` VARCHAR(200) NOT NULL,
  `description` TEXT NOT NULL,
  `priority` VARCHAR(45) NOT NULL,
  `status` VARCHAR(20) NOT NULL DEFAULT 'Open',
  `createdAt` DATETIME NOT NULL,
  `updatedAt` DATETIME DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `referenceCode_UNIQUE` (`referenceCode`),
  KEY `fk_ServiceRequests_Categories_idx` (`Categories_id`),
  KEY `idx_ServiceRequests_Status` (`status`),
  KEY `idx_ServiceRequests_Priority` (`priority`),
  KEY `idx_ServiceRequests_CreatedAt` (`createdAt`),
  KEY `idx_ServiceRequests_Email_Title` (`requesterEmail`, `title`),
  CONSTRAINT `fk_ServiceRequests_Categories`
    FOREIGN KEY (`Categories_id`) REFERENCES `categories` (`id`)
    ON DELETE RESTRICT
    ON UPDATE CASCADE,
  CONSTRAINT `chk_ServiceRequests_Priority`
    CHECK (`priority` IN ('Low', 'Medium', 'High')),
  CONSTRAINT `chk_ServiceRequests_Status`
    CHECK (`status` IN ('Open', 'In Progress', 'Resolved', 'Closed'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- 3. Audit Log Table: requeststatushistory
-- ---------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `requeststatushistory` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `ServiceRequests_id` INT NOT NULL,
  `previousStatus` VARCHAR(20) DEFAULT NULL,
  `newStatus` VARCHAR(20) NOT NULL,
  `note` TEXT,
  `changedAt` DATETIME NOT NULL,
  PRIMARY KEY (`id`),
  KEY `fk_RequestStatusHistory_ServiceRequests1_idx` (`ServiceRequests_id`),
  KEY `idx_RequestStatusHistory_ChangedAt` (`changedAt`),
  CONSTRAINT `fk_RequestStatusHistory_ServiceRequests1`
    FOREIGN KEY (`ServiceRequests_id`) REFERENCES `servicerequests` (`id`)
    ON DELETE CASCADE
    ON UPDATE CASCADE,
  CONSTRAINT `chk_RequestStatusHistory_NewStatus`
    CHECK (`newStatus` IN ('Open', 'In Progress', 'Resolved', 'Closed'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- Sample Seed Data
-- ---------------------------------------------------------------------
INSERT IGNORE INTO `categories` (`id`, `name`) VALUES
  (1, 'Hardware'),
  (2, 'Software'),
  (3, 'Network'),
  (4, 'Security & Access'),
  (5, 'Other');

INSERT IGNORE INTO `servicerequests`
  (`id`, `referenceCode`, `requesterName`, `requesterEmail`, `Categories_id`, `title`, `description`, `priority`, `status`, `createdAt`, `updatedAt`)
VALUES
  (1, 'SR-0001', 'Nimali Silva', 'nimalis@slic.lk', 2, 'VPN client installation', 'Please install and configure the corporate VPN client on my laptop.', 'Medium', 'In Progress', '2026-11-19 11:39:00', '2026-11-20 09:15:00'),
  (2, 'SR-0002', 'Kasun Perera', 'kasunp@slic.lk', 1, 'Laptop screen flickering', 'Display flickers intermittently when connected to the docking station.', 'High', 'Open', '2026-12-15 10:36:00', NULL),
  (3, 'SR-0003', 'Amaya Fernando', 'amayaf@slic.lk', 3, 'Office Wi-Fi dropouts', 'Frequent disconnections on the 3rd floor conference room access point.', 'Medium', 'Resolved', '2026-12-16 09:00:00', '2026-12-17 14:20:00'),
  (4, 'SR-0004', 'Nuwan Jayasinghe', 'nuwanj@slic.lk', 4, 'Shared drive access request', 'Need read-only access to the Finance Q4 archive folder.', 'Low', 'Closed', '2026-12-10 08:45:00', '2026-12-12 16:10:00');

INSERT IGNORE INTO `requeststatushistory`
  (`id`, `ServiceRequests_id`, `previousStatus`, `newStatus`, `note`, `changedAt`)
VALUES
  (1, 1, NULL, 'Open', 'Service request submitted.', '2026-11-19 11:39:00'),
  (2, 1, 'Open', 'In Progress', 'Assigned to IT desktop support team.', '2026-11-20 09:15:00'),
  (3, 2, NULL, 'Open', 'Service request submitted.', '2026-12-15 10:36:00'),
  (4, 3, NULL, 'Open', 'Service request submitted.', '2026-12-16 09:00:00'),
  (5, 3, 'Open', 'In Progress', 'Checking access point firmware and channel interference.', '2026-12-16 11:00:00'),
  (6, 3, 'In Progress', 'Resolved', 'Updated AP firmware and rebooted controller; signal stable.', '2026-12-17 14:20:00'),
  (7, 4, NULL, 'Open', 'Service request submitted.', '2026-12-10 08:45:00'),
  (8, 4, 'Open', 'In Progress', 'Obtaining manager approval for Finance archive access.', '2026-12-10 15:00:00'),
  (9, 4, 'In Progress', 'Resolved', 'Read-only group membership granted and verified.', '2026-12-11 10:30:00'),
  (10, 4, 'Resolved', 'Closed', 'Confirmed access with requester. Closing ticket.', '2026-12-12 16:10:00');
