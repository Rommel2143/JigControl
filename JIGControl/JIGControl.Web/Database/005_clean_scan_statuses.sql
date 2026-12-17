-- Run once against the `jigmonitoring` database (any time after 001). Data cleanup only, no schema change.
-- Older scans stored inventory_status as typed: "AVAILABLE", "INUSE", "IN USE", "UNDER REPAIR", and a few have a
-- QR code ("TRCJIG|989") scanned into the status field. This rewrites them to the standard statuses
-- (Available, In-Use, Under Repair, For Modification, Other). The web app now rejects anything else on new scans.
-- Unrecognised values become 'Other' and the original text is kept in inventory_remarks, so nothing is lost.

-- 1. Preview: what will change (run this first and check it).
SELECT inventory_status, COUNT(*) AS scans
FROM jig_inventory
WHERE inventory_status NOT IN ('Available', 'In-Use', 'Under Repair', 'For Modification', 'Other')
   OR inventory_status IS NULL
GROUP BY inventory_status
ORDER BY scans DESC;

START TRANSACTION;

-- 2. Spelling variants: compare ignoring case, spaces and dashes.
UPDATE jig_inventory
SET inventory_status = CASE UPPER(REPLACE(REPLACE(TRIM(inventory_status), ' ', ''), '-', ''))
        WHEN 'AVAILABLE'       THEN 'Available'
        WHEN 'INUSE'           THEN 'In-Use'
        WHEN 'UNDERREPAIR'     THEN 'Under Repair'
        WHEN 'FORMODIFICATION' THEN 'For Modification'
        WHEN 'OTHER'           THEN 'Other'
        ELSE inventory_status END
WHERE UPPER(REPLACE(REPLACE(TRIM(inventory_status), ' ', ''), '-', ''))
      IN ('AVAILABLE', 'INUSE', 'UNDERREPAIR', 'FORMODIFICATION', 'OTHER')
  AND inventory_status NOT IN ('Available', 'In-Use', 'Under Repair', 'For Modification', 'Other');

-- 3. A status followed by a scanned QR code ("AVAILABLETRCJIG|138"): keep the status part.
UPDATE jig_inventory
SET inventory_remarks = TRIM(CONCAT(COALESCE(inventory_remarks, ''), ' [original status: ', inventory_status, ']')),
    inventory_status = 'Available'
WHERE UPPER(inventory_status) LIKE 'AVAILABLETRCJIG|%';

-- 4. Anything still unrecognised (e.g. "TRCJIG|989"): 'Other', original text kept in the remarks.
UPDATE jig_inventory
SET inventory_remarks = TRIM(CONCAT(COALESCE(inventory_remarks, ''), ' [original status: ', COALESCE(inventory_status, ''), ']')),
    inventory_status = 'Other'
WHERE inventory_status NOT IN ('Available', 'In-Use', 'Under Repair', 'For Modification', 'Other')
   OR inventory_status IS NULL;

-- 5. Check: should list only the five standard statuses. Then COMMIT (or ROLLBACK if anything looks wrong).
SELECT inventory_status, COUNT(*) AS scans FROM jig_inventory GROUP BY inventory_status ORDER BY scans DESC;

-- COMMIT;
