Create database FinalTry
  
Create table [PolicesTbl]
(
    EmpCode int Not Null Primary Key identity(1,1),
	EmpName varchar(50) Not Null,
	EmpAddress varchar(150) Not Null,
	EmpPhone varchar(20) Not Null,
	EmpDes varchar(50) Not Null,
	EmpPas varchar(50) Not Null
);
--Insert into Polices(EmpName,EmpAddress,EmpPhone,EmpDes,EmpPas) VALUES ('John Doe', '123 Main St', '555-1234', 'Officer', 'password123');

 Select* from Police
Create table [CriminalTbl]
(
    CrCode int Not Null Primary Key identity(1,1),
	CrName varchar(50) Not Null,
	CrAddress varchar(150) Not Null,
	CrActivites varchar(200) Not Null
);
--Insert into CriminalTbl(CrName,CrAddress,CrActivities) VALUES ('Jane Smith', '456 Elm St', 'Theft, Assault');


Create table [CaseTbl]
(
    CNum int Not Null Primary Key identity(1,1),
	CType varchar(100) Not Null,
	CHeading varchar(150) Not Null,
	CDetail varchar(150) Not Null,
	CPlace varchar(100) Not Null,
	CDate varchar(100) Not Null,
	CPerson int Not Null,
	CPersonName varchar(100) Not Null,
	
	Constraint FK1 Foreign Key (CPerson)   References CriminalTbl(CrCode),
	

);
--Insert into CaseTbl(CType,CHeading,CDetail,CPlace,CDate,CPerson,CPersonName,polCode,polName) VALUES('Theft', 'Robbery at Main Street', 'Stolen jewelry and cash', 'Main Street', '2024-05-12', 1234, 'John Doe', 5678, 'Local Police Department');


Create table [ChargesTbl]
(
    ChNum int Not Null Primary Key Identity(1,1),
	CaseCode int Not Null,
	CaseHeading varchar(150) Not Null,
	ChargeSheet varchar(230) Not Null,
	Remarks varchar(230) Not Null,
	polCode int Not Null,
	
	Constraint FK2 Foreign Key (polCode)   References PolicesTbl(EmpCode),
	Constraint FK3 Foreign Key (CaseCode)   References CaseTbl(CNum)

);
--Insert into ChargesTbl(CaseCode,CaseHeading,ChargeSheet,Remarks,polCode,polName) VALUES (12345, 'Assault Case', 'Assault on victim with a weapon', 'Suspect apprehended at scene', 5678, 'Local Police Department');

--Views--
CREATE VIEW CaseDetailsView 
AS
SELECT
    c.CNum AS CaseNumber,
    c.CType AS CaseType,
    c.CHeading AS CaseHeading,
    c.CDetail AS CaseDetail,
    c.CPlace AS CasePlace,
    c.CDate AS CaseDate,
    cr.CrName AS CriminalName,
    cr.CrAddress AS CriminalAddress,
    p.EmpName AS OfficerName,
    p.EmpDes AS OfficerDesignation
FROM
    CaseTbl c
JOIN
    CriminalTbl cr ON c.CPerson = cr.CrCode
JOIN
    ChargesTbl ch ON c.CNum = ch.CaseCode
JOIN
    PolicesTbl p ON ch.polCode = p.EmpCode;

CREATE VIEW CriminalActivitiesView
AS
SELECT
    cr.CrCode AS CriminalCode,
    cr.CrName AS CriminalName,
    cr.CrAddress AS CriminalAddress,
    cr.CrActivites AS CriminalActivities,
    c.CNum AS CaseNumber,
    c.CType AS CaseType,
    c.CHeading AS CaseHeading,
    c.CDetail AS CaseDetail,
    c.CPlace AS CasePlace,
    c.CDate AS CaseDate
FROM
    CriminalTbl cr
JOIN
    CaseTbl c ON cr.CrCode = c.CPerson;


