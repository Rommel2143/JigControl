-- Run once against the `jigmonitoring` database (JIG tables moved there from `trcsystem` on 2026-11-11). Adds one photo per JIG for JIGControl.Web.
-- imageUrl holds the web path of the main photo, /uploads/jigs/{jig_id}/{guid}.ext (older rows: a share path; NULL = no photo).
-- Nullable and additive.
ALTER TABLE jig_masterlist ADD COLUMN imageUrl VARCHAR(500) NULL;
