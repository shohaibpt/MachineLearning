-- Adds "Pilots" and changes "PilotMissions"."pilotId" from the pilot number to "Pilots"."Id".
-- Run once. Everything is in one transaction, so a failure changes nothing.
BEGIN;

CREATE TABLE "Pilots" (
    "Id"          uuid   PRIMARY KEY DEFAULT gen_random_uuid(),
    "pilotNumber" bigint NOT NULL UNIQUE,
    "fullName"    text   NOT NULL
);

-- The names are made-up sample data.
INSERT INTO "Pilots" ("pilotNumber", "fullName")
SELECT n, CASE n
              WHEN 1001 THEN 'Arjun Menon'
              WHEN 1002 THEN 'Sara Thomas'
              WHEN 1003 THEN 'David Joseph'
              ELSE 'Pilot ' || n
          END
FROM (SELECT DISTINCT "pilotId" AS n FROM "PilotMissions") AS numbers
ORDER BY n;

ALTER TABLE "PilotMissions" ADD COLUMN "pilotUid" uuid;

UPDATE "PilotMissions" m SET "pilotUid" = p."Id"
FROM "Pilots" p WHERE p."pilotNumber" = m."pilotId";

ALTER TABLE "PilotMissions" DROP COLUMN "pilotId";
ALTER TABLE "PilotMissions" RENAME COLUMN "pilotUid" TO "pilotId";
ALTER TABLE "PilotMissions" ALTER COLUMN "pilotId" SET NOT NULL;
ALTER TABLE "PilotMissions"
    ADD CONSTRAINT "PilotMissions_pilotId_fkey" FOREIGN KEY ("pilotId") REFERENCES "Pilots" ("Id");
CREATE INDEX "PilotMissions_pilotId_idx" ON "PilotMissions" ("pilotId");

COMMIT;
