-- Migration: 02-2026-01-02-remove-columns
-- Description: Remove SwitchTable0 and Classification columns from NLSFB2005 table
-- Author: 
-- Created: 2026-01-02

-- UP: Remove columns
ALTER TABLE NLSFB2005 DROP COLUMN SwitchTable0;
ALTER TABLE NLSFB2005 DROP COLUMN Classification;

-- DOWN: Add columns back (rollback)
-- ALTER TABLE NLSFB2005 ADD COLUMN SwitchTable0 NVARCHAR(255); -- wisseltabel(0)
-- ALTER TABLE NLSFB2005 ADD COLUMN Classification NVARCHAR(255); -- 2005 Classificatie
