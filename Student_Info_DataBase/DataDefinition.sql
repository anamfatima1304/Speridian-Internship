-- Creating the Database
create Database Student_Information;

-- Using the DataBase
use Student_Information;

------------------------------------------------------------------------------------------------------------------------------------
---------------------------------------------------------Class Table ---------------------------------------------------------------
------------------------------------------------------------------------------------------------------------------------------------


-- Creating Table 
CREATE TABLE class(
	class_id INT PRIMARY KEY IDENTITY,
	class_name VARCHAR(3) NOT NULL,
);

-- Apply UNIQUE constraint to class name
ALTER TABLE class ADD UNIQUE (class_name); 

-- Removing constraints using alter
-- PRIMARY KEY DROP
ALTER TABLE class drop constraint PK__class__FDF479860BC38048;
-- NOT NULL DROP
ALTER TABLE class alter column  class_name VARCHAR(3) NULL;

-- Adding constraints using alter again
ALTER TABLE class add PRIMARY KEY (class_id);
ALTER TABLE class alter column  class_name VARCHAR(3) NOT NULL; 

-- Renaming class table
-- sp_rename 'class', 'newclass';
-- sp_rename 'newclass', 'class';


------------------------------------------------------------------------------------------------------------------------------------
---------------------------------------------------------Studnet Table -------------------------------------------------------------
------------------------------------------------------------------------------------------------------------------------------------
-- Creating Table 
CREATE TABLE student(
	student_id INT PRIMARY KEY,
	first_name VARCHAR(50) NOT NULL,
	second_name VARCHAR(50),
	dob DATE NOT NULL,
	class_id INT FOREIGN KEY REFERENCES	class(class_id),
);

-- Removing constraints using alter
-- PRIMARY KEY DROP
ALTER TABLE student drop constraint PK__student__2A33069AF239DD99;
-- NOT NULL DROP
ALTER TABLE student alter column  first_name VARCHAR(50) NULL;
ALTER TABLE student alter column  dob DATE NULL;
-- FOREIGN KEY DROP
ALTER TABLE student drop constraint [FK__student__class_i__4CA06362];

-- Adding constraints using alter again
ALTER TABLE student add PRIMARY KEY (student_id);
ALTER TABLE student alter column  first_name VARCHAR(50) NOT NULL; 
ALTER TABLE student alter column  dob VARCHAR(50) NOT NULL; 
ALTER TABLE student add FOREIGN KEY (class_id) REFERENCES class(class_id) on UPDATE CASCADE ON DELETE SET NULL;

-- Adding GUID to Student
ALTER TABLE student ADD student_guid UNIQUEIDENTIFIER DEFAULT NEWID();
UPDATE student SET student_guid = NEWID() WHERE student_guid IS NULL;
ALTER TABLE student ADD CONSTRAINT UQ_student_guid UNIQUE(student_guid);

-- Renaming student table
-- sp_rename 'student', 'newstudent';
-- sp_rename 'newstudent', 'student';

------------------------------------------------------------------------------------------------------------------------------------
---------------------------------------------------------Subjects Table ------------------------------------------------------------
------------------------------------------------------------------------------------------------------------------------------------
-- Creating Table 
CREATE TABLE subjects(
	subject_id INT PRIMARY KEY,
	subject_name VARCHAR(50) NOT NULL,
);

-- Apply UNIQUE constraint to subject name
ALTER TABLE subjects ADD UNIQUE (subject_name); 

-- Removing constraints using alter
-- PRIMARY KEY DROP
ALTER TABLE subjects drop constraint [PK__subjects__5004F660FA7BB251];
-- NOT NULL DROP
ALTER TABLE subjects alter column  subject_name VARCHAR(50) NULL;

-- Adding constraints using alter again
ALTER TABLE subjects add PRIMARY KEY (subject_id);
ALTER TABLE subjects alter column  subject_name VARCHAR(50) NOT NULL; 

-- Renaming subjects table
-- sp_rename 'subjects', 'newsubject';
-- sp_rename 'newsubject', 'subjects';

------------------------------------------------------------------------------------------------------------------------------------
-------------------------------------------------------Enrollments Table -----------------------------------------------------------
------------------------------------------------------------------------------------------------------------------------------------
-- Creating Table 
CREATE TABLE Enrollments(
	student_id INT FOREIGN KEY REFERENCES student(student_id),
	subject_id INT FOREIGN KEY REFERENCES subjects(subject_id),
	enrollment_date DATE NOT NULL,
	PRIMARY KEY(student_id, subject_id),
);

-- Removing constraints using alter
-- PRIMARY KEY DROP
ALTER TABLE Enrollments drop constraint [PK__Enrollme__55EC410213C9EE7D];
-- NOT NULL DROP
ALTER TABLE Enrollments alter column enrollment_date VARCHAR(50) NULL;
-- FOREIGN KEY DROP
ALTER TABLE Enrollments drop constraint [FK__Enrollmen__class__5CD6CB2B];
ALTER TABLE Enrollments drop constraint [FK__Enrollmen__stude__5BE2A6F2];

-- Adding constraints using alter again
ALTER TABLE Enrollments add PRIMARY KEY (student_id, class_id);
ALTER TABLE Enrollments alter column enrollment_date DATE NOT NULL; 
ALTER TABLE Enrollments add FOREIGN KEY (student_id) REFERENCES student(student_id); 
ALTER TABLE Enrollments add FOREIGN KEY (class_id) REFERENCES class(class_id); 

-- Renaming enrollments table
-- sp_rename 'Enrollments', 'newEnrollments';
-- sp_rename 'newEnrollments', 'Enrollments';


------------------------------------------------------------------------------------------------------------------------------------
-------------------------------------------------------Attendance Table -----------------------------------------------------------
------------------------------------------------------------------------------------------------------------------------------------
-- Creating Table 
CREATE TABLE Attendance(
	student_id INT FOREIGN KEY REFERENCES student(student_id),
	attendance_date DATE NOT NULL,
	status CHAR(1) CHECK(status in ('P','A')),
	PRIMARY KEY(student_id, attendance_date),
);

-- Removing constraints using alter
-- PRIMARY KEY DROP
ALTER TABLE Attendance drop constraint [PK__Attendan__E30E9A424D33068E];
-- NOT NULL DROP
ALTER TABLE Attendance alter column attendance_date DATE NULL;
-- FOREIGN KEY DROP
ALTER TABLE Attendance drop constraint [FK__Attendanc__stude__628FA481];
-- CHECK DROP
ALTER TABLE Attendance drop constraint [CK__Attendanc__statu__6383C8BA];

-- Adding constraints using alter again
ALTER TABLE Attendance add PRIMARY KEY (student_id, attendance_date);
ALTER TABLE Attendance alter column attendance_date DATE NOT NULL; 
ALTER TABLE Attendance add FOREIGN KEY (student_id) REFERENCES student(student_id); 
ALTER TABLE Attendance ADD CONSTRAINT CHK_Attendance_Status CHECK (status IN ('P', 'A'));

-- Renaming Attendance table
-- sp_rename 'Attendance', 'newAttendance';
-- sp_rename 'newAttendance', 'Attendance';

-- Adding a default Value for attendance
ALTER TABLE Attendance ADD CONSTRAINT Df_Attendance DEFAULT 'A' FOR status;

------------------------------------------------------------------------------------------------------------------------------------
-------------------------------------------------------Furthur Definitions----------------------------------------------------------
------------------------------------------------------------------------------------------------------------------------------------

-- Change database name
alter database Student_Information modify name=New_Student_Information;

-- Add new columns
Alter Table student ADD city VARCHAR(30);
ALTER TABLE student ADD CONSTRAINT DF_city DEFAULT 'Layyah' FOR city; --applies default to new vakues only

-- Dropping the column 
ALTER TABLE student DROP CONSTRAINT [DF_city];
ALTER TABLE student DROP column city;

--- Add column with default applied to existing values also 
ALTER TABLE student ADD city VARCHAR(30) CONSTRAINT DF_city DEFAULT 'Layyah' WITH VALUES;

-- Change Datatype of column
ALTER TABLE student ALTER column city VARCHAR(20);

-- Adding new columns
ALTER TABLE Enrollments ADD total_marks INT CHECK (total_marks >= 0);
ALTER TABLE Enrollments ADD grade CHAR(1) CHECK (grade IN ('A', 'B', 'C', 'D', 'F'));
ALTER TABLE student ADD gender CHAR(1) CHECK (gender IN ('M', 'F'));
ALTER TABLE subjects ADD subject_type VARCHAR(20);

-- Adding new nchar column
ALTER TABLE student ADD urdu_name NVARCHAR(20);
Update student set urdu_name = N'انعم ' WHERE student_id=1;
select * from student;
------------------------------------------------------------------------------------------------------------------------------------
-------------------------------------------------------Student Audit Table ---------------------------------------------------------
------------------------------------------------------------------------------------------------------------------------------------

-- Difference between Now and Getdate?
CREATE TABLE student_audit (
    audit_id INT IDENTITY PRIMARY KEY,
    student_id INT,
    operation_type VARCHAR(10),
    changed_on DATETIME DEFAULT GETDATE(),
);

------------------------------------------------------------------------------------------------------------------------------------
-------------------------------------------------------Indexes------------ ---------------------------------------------------------
------------------------------------------------------------------------------------------------------------------------------------

-- Single column non-clustered index
create nonclustered index IX_studentFirstName ON student(first_name);

-- Multi column non-clustered index
create nonclustered index IX_studentGenderandClass ON student(gender, class_id);

sp_helpindex 'student';

-- Dropping Primary key to remove the non-clustered index from attendance table
alter table attendance drop constraint [PK__Attendan__E30E9A423E9E2A4E];

create clustered index IX_AttendanceClustered on attendance(student_id desc, attendance_date);

sp_helpindex 'attendance';

-- Dropping index and creating unique clustered index again
Drop index IX_AttendanceClustered ON attendance;
create unique clustered index IX_AttendanceClustered on attendance(student_id desc, attendance_date);

sp_helpindex 'attendance';

-- Unique non clustered index on subject_name
create unique nonclustered index IX_SubjectNonClustered on subjects(subject_name Asc);
sp_helpindex 'subjects'; 

-- Local temporary tables
create table #local_temp (
    id int,
    name varchar(50)
);

insert into #local_temp values (1, 'anam'), (2, 'fatima');

select * from #local_temp;

-- Global Temporary Tables
create table ##global_temp (
    id int,
    subject varchar(50)
);

insert into ##global_temp values (101, 'math'), (102, 'english');

select * from ##global_temp;

-- Creating Roles
create role dbStoreProcedureOnlyAccess
grant execute to dbStoreProcedureOnlyAccess

------------------------------------------------------------------------------------------------------------------------------------
-------------------------------------------------------DDL Triggers ----------------------------------------------------------------
------------------------------------------------------------------------------------------------------------------------------------

-- DDL Triggers


-- Trigger for Create table
create or alter trigger tr_create_table
on database
for create_table
as
begin
    print 'A new table has been created.';
end;

create table demo (id int);

-- Trigger for Alter table
create trigger tr_alter_table
on database
for alter_table
as
begin
    print 'A table has been altered.';
end;

alter table demo add first_name varchar(20);

-- trigger for drop table
create trigger tr_drop_table
on database
for drop_table
as
begin
    print 'A table has been dropped.';
end;

drop table demo;

-- trigger for create view
create trigger tr_create_view
on database
for create_view
as
begin
    print 'A new view has been created.';
end;

create view demo_view as select student_id, first_name from student;

-- trigger for alter view
create trigger tr_alter_view
on database
for alter_view
as
begin
    print 'A view has been altered.';
end;

alter view demo_view as select student_id, first_name, city from student;

-- trigger for drop view
create trigger tr_drop_view
on database
for drop_view
as
begin
    print 'A view has been dropped.';
end;

drop view demo_view;

-- Server scoped trigger 
-- create server-scoped trigger to block create table
create trigger tr_block_create_table_server
on all server
for create_table
as
begin
    print 'Table creation is blocked by server-level trigger.';
    rollback;
end;

-- create a table (this will be blocked)
create table server_table (id int);

-- disable the server trigger
disable trigger tr_block_create_table_server on all server;

-- create table successfully
create table allowed_table (id int);
