-- Run once against the `jigmonitoring` database (JIG tables moved there from `trcsystem` on 2026-11-11), after 001. Extra photos (up to 4) and PDF documents per JIG
-- for JIGControl.Web; the main photo stays in jig_masterlist.imageUrl.
-- file_url is the web path "/uploads/jigs/{jig_id}/{guid}.ext" of the file under the web app's wwwroot/uploads.
-- New table only: the WinForms app is not affected.
CREATE TABLE IF NOT EXISTS jig_attachments (
    attachment_id INT AUTO_INCREMENT PRIMARY KEY,
    jig_id        INT          NOT NULL,
    kind          VARCHAR(10)  NOT NULL,          -- 'image' or 'pdf'
    file_url      VARCHAR(500) NOT NULL,
    original_name VARCHAR(255) NOT NULL,
    size_bytes    INT          NOT NULL,
    user_id       INT          NULL,              -- jig_users.user_id of the uploader
    uploaded_at   DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    KEY ix_jig_attachments_jig (jig_id, kind)
);
