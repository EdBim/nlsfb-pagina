-- SQL Script to create table based on Stamdata 2005 NL-SfB tabel1.xsd
-- Table: Stamdata_2005_NL_SfB_tabel1

CREATE TABLE NLSFB2005 (
    ID INTEGER PRIMARY KEY, -- ID2005
    ParentID INTEGER,
    koppeling INTEGER,
    ClassCodeNotation NVARCHAR(255), -- 2005 Class-Codenotatie
    ClassTextNotation NVARCHAR(255), -- 2005 Class-tekstcodenotatie
    Description NVARCHAR(255), -- 2005 Omschrijving
    Remarks NVARCHAR(255), -- 2005 Opmerkingen
    SwitchTable0 NVARCHAR(255), -- wisseltabel(0)
    DescriptionEn NVARCHAR(255), -- 2005 Omschrijving-en
    Classification NVARCHAR(255), -- 2005 Classificatie
    Icon NVARCHAR(255) -- 2005 Icoon
);
-- Indexes for performance optimization
CREATE INDEX IDX_NLSFB2005_ParentID ON NLSFB2005 (ParentID);
