-- Run once against the `jigmonitoring` database, after 002. QR sticker (label) requests for JIGs.
-- Operators request a sticker from the scanner app or the web JIG page (damaged, missing, faded label...);
-- every new JIG gets a 'New JIG' request automatically. Admins see them on the web Sticker Requests page.
-- At most one open ('Pending') request per JIG is kept by the apps.
CREATE TABLE IF NOT EXISTS jig_sticker_requests (
    request_id    INT AUTO_INCREMENT PRIMARY KEY,
    jig_id        INT          NOT NULL,
    reason        VARCHAR(30)  NOT NULL,             -- New JIG, Damaged, Missing, Faded, Wrong info, Other
    remarks       VARCHAR(255) NULL,
    status        VARCHAR(15)  NOT NULL DEFAULT 'Pending',   -- Pending, Printed, Cancelled
    requested_by  INT          NULL,                 -- jig_users.user_id (NULL = automatic)
    requested_at  DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    handled_by    INT          NULL,                 -- admin who marked it Printed/Cancelled
    handled_at    DATETIME     NULL,
    KEY ix_sticker_status (status, requested_at),
    KEY ix_sticker_jig (jig_id, status)
);
