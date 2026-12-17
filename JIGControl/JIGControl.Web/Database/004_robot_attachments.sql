-- Run once against the `jigmonitoring` database, after 003. Robot Attachments: items that were recorded as JIGs
-- but are robot attachments. They have their own master list and are NOT part of the monthly JIG inventory
-- (no scanning, not counted as expected or missing).
-- Items moved from jig_masterlist keep their old id in former_jig_id, so their old QR sticker (TRCJIG|<id>) is
-- recognised by the scanner ("this is a Robot Attachment") and moving one back to the JIG list restores the same
-- jig_id with its scan history. The web app moves their photos/files to /uploads/robotattachments/<robot_id>/.
-- New tables only.
CREATE TABLE IF NOT EXISTS robot_masterlist (
    robot_id      INT AUTO_INCREMENT PRIMARY KEY,
    control_no    VARCHAR(255) NOT NULL,
    partname      VARCHAR(255) NOT NULL,
    partcode      VARCHAR(100) NOT NULL,
    section       VARCHAR(100) NOT NULL,
    status        VARCHAR(255) NOT NULL DEFAULT 'Available',
    imageUrl      VARCHAR(500) NULL,                  -- main photo web path, as jig_masterlist.imageUrl
    former_jig_id INT          NULL,                  -- jig_masterlist.jig_id it was moved from (NULL = added here)
    moved_by      INT          NULL,                  -- jig_users.user_id who moved it from the JIG list
    moved_at      DATETIME     NULL,
    `timestamp`   TIMESTAMP    NOT NULL DEFAULT current_timestamp(),   -- date added (kept from the JIG when moved)
    updatestamp   TIMESTAMP    NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
    UNIQUE KEY uniq_robot_section_control (section, control_no),
    UNIQUE KEY uniq_robot_former_jig (former_jig_id)
);

-- Extra photos (up to 4) and PDF documents (up to 5) per Robot Attachment, as jig_attachments.
CREATE TABLE IF NOT EXISTS robot_files (
    file_id       INT AUTO_INCREMENT PRIMARY KEY,
    robot_id      INT          NOT NULL,
    kind          VARCHAR(10)  NOT NULL,              -- 'image' or 'pdf'
    file_url      VARCHAR(500) NOT NULL,
    original_name VARCHAR(255) NOT NULL,
    size_bytes    INT          NOT NULL,
    user_id       INT          NULL,
    uploaded_at   DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    KEY ix_robot_files_robot (robot_id, kind)
);
