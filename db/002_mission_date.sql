-- Replaces "Year" and "Month" on "PilotMissions" with one "MissionDate" column.
-- Run once. Everything is in one transaction, so a failure changes nothing.
BEGIN;

ALTER TABLE "PilotMissions" ADD COLUMN "MissionDate" timestamp without time zone;

-- Sample data: a random day and time (to the minute) inside each row's own month.
-- All dates must be before October 2026, so later rows move to December 2023,
-- the month before the data starts, which no other row uses.
SELECT setseed(0.42);
UPDATE "PilotMissions" m
SET "MissionDate" = date_trunc('minute', s.month_start + random() * (s.month_start + interval '1 month' - s.month_start))
FROM (
    SELECT "Id",
           CASE WHEN make_date("Year", "Month", 1) >= date '2026-10-01'
                THEN timestamp '2023-12-01'
                ELSE make_date("Year", "Month", 1)::timestamp
           END AS month_start
    FROM "PilotMissions"
) AS s
WHERE s."Id" = m."Id";

ALTER TABLE "PilotMissions" ALTER COLUMN "MissionDate" SET NOT NULL;
ALTER TABLE "PilotMissions" DROP COLUMN "Year";
ALTER TABLE "PilotMissions" DROP COLUMN "Month";

COMMIT;
