CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
    "ProductVersion" TEXT NOT NULL
);

BEGIN TRANSACTION;
CREATE TABLE "Apartments" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Apartments" PRIMARY KEY AUTOINCREMENT,
    "ApartmentNumber" TEXT NOT NULL,
    "Floor" INTEGER NOT NULL,
    "Status" TEXT NOT NULL,
    "CreatedAt" TEXT NOT NULL
);

CREATE TABLE "People" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_People" PRIMARY KEY AUTOINCREMENT,
    "FirstName" TEXT NOT NULL,
    "LastName" TEXT NOT NULL,
    "PhoneNumber" TEXT NOT NULL,
    "Email" TEXT NULL,
    "PersonType" TEXT NOT NULL,
    "Title" TEXT NULL,
    "CompanyName" TEXT NULL,
    "ApartmentId" INTEGER NULL,
    "CreatedAt" TEXT NOT NULL,
    CONSTRAINT "FK_People_Apartments_ApartmentId" FOREIGN KEY ("ApartmentId") REFERENCES "Apartments" ("Id") ON DELETE RESTRICT
);

CREATE TABLE "MaintenanceRequests" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_MaintenanceRequests" PRIMARY KEY AUTOINCREMENT,
    "Title" TEXT NOT NULL,
    "Description" TEXT NOT NULL,
    "Category" TEXT NOT NULL,
    "Priority" TEXT NOT NULL,
    "Status" TEXT NOT NULL,
    "ResidentId" INTEGER NOT NULL,
    "ApartmentId" INTEGER NOT NULL,
    "UpdatedAt" TEXT NULL,
    "AiSuggestedCategory" TEXT NULL,
    "AiConfidence" REAL NULL,
    "CreatedAt" TEXT NOT NULL,
    CONSTRAINT "FK_MaintenanceRequests_Apartments_ApartmentId" FOREIGN KEY ("ApartmentId") REFERENCES "Apartments" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_MaintenanceRequests_People_ResidentId" FOREIGN KEY ("ResidentId") REFERENCES "People" ("Id") ON DELETE RESTRICT
);

CREATE UNIQUE INDEX "IX_Apartments_ApartmentNumber" ON "Apartments" ("ApartmentNumber");

CREATE INDEX "IX_MaintenanceRequests_ApartmentId" ON "MaintenanceRequests" ("ApartmentId");

CREATE INDEX "IX_MaintenanceRequests_Category" ON "MaintenanceRequests" ("Category");

CREATE INDEX "IX_MaintenanceRequests_Priority" ON "MaintenanceRequests" ("Priority");

CREATE INDEX "IX_MaintenanceRequests_ResidentId" ON "MaintenanceRequests" ("ResidentId");

CREATE INDEX "IX_MaintenanceRequests_Status" ON "MaintenanceRequests" ("Status");

CREATE INDEX "IX_People_ApartmentId" ON "People" ("ApartmentId");

CREATE INDEX "IX_People_LastName_FirstName" ON "People" ("LastName", "FirstName");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261219173040_InitialCreate', '10.0.16');

COMMIT;

