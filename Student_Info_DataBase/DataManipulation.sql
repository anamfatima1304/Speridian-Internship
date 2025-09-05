USE Student_Information;

-- Inserting data in Class table
 INSERT INTO class (class_name) VALUES ('A1'), ('B1'), ('C1');

 -- Inserting data in student table
 INSERT INTO student (student_id, first_name, second_name, dob, class_id) VALUES (1, 'Anam', 'Fatima', '2004-09-13', 1), (2, 'Atiqa', 'Shaheen', '2003-09-09', 2), 
 (3, 'Ayesha', 'Tahir', '2005-05-12', 1), (4, 'Fatima', 'Aleeza', '2006-12-30', 3);

 -- Inserting data in subjects table
 INSERT INTO subjects (subject_id, subject_name) VALUES (101, 'Mathematics'), (102, 'Science'), (103, 'Urdu'), (104, 'English');

 -- Inserting data in Enrollments table
 INSERT INTO Enrollments (student_id, subject_id, enrollment_date) VALUES (1, 101, '2025-06-10'), (2, 102, '2025-06-12'), (3, 101, '2025-06-10'), (4, 103, '2025-06-15');
 
 -- Inserting data in Ateendance table
 INSERT INTO Attendance (student_id, attendance_date, status) VALUES (1, '2025-07-10', 'P'), (2, '2025-07-10', 'A'), (3, '2025-07-10', 'P'), (4, '2025-07-10', 'P'), (1, '2025-07-09', 'A'), (2, '2025-07-09', 'P'), (3, '2025-07-09', 'P'), (4, '2025-07-09', 'A');

-- Inserting in the new columns
-- Total marks in Enrollments
UPDATE Enrollments SET total_marks = 85 WHERE student_id = 1 AND subject_id = 101;
UPDATE Enrollments SET total_marks = 74 WHERE student_id = 2 AND subject_id = 102;
UPDATE Enrollments SET total_marks = 91 WHERE student_id = 3 AND subject_id = 101;
UPDATE Enrollments SET total_marks = 66 WHERE student_id = 4 AND subject_id = 103;

-- Grade in Enrollments
UPDATE Enrollments SET grade = 'A' WHERE student_id = 1 AND subject_id = 101;
UPDATE Enrollments SET grade = 'B' WHERE student_id = 2 AND subject_id = 102;
UPDATE Enrollments SET grade = 'A' WHERE student_id = 3 AND subject_id = 101;
UPDATE Enrollments SET grade = 'C' WHERE student_id = 4 AND subject_id = 103;

-- subject type in subjects
UPDATE subjects SET subject_type = 'Science' WHERE subject_id IN (101, 102);
UPDATE subjects SET subject_type = 'Language' WHERE subject_id IN (103, 104);

-- Gender in Students
UPDATE student SET gender = 'F' WHERE student_id IN (1, 2, 3, 4);

-- Adding more data records of male gender to student
-- Inserting male students
INSERT INTO student (student_id, first_name, second_name, dob, class_id, gender, city)
VALUES 
(5, 'Waqas', 'Shahud', '2004-07-20', 1, 'M', 'Multan'),
(6, 'Abdul', 'Hadi', '2003-11-15', 2, 'M', 'Lahore'),
(7, 'Hammad', 'Mustafa', '2005-02-28', 3, 'M', 'Karachi');

-- Changing city in 3 records
UPDATE student SET city = 'Multan' WHERE student_id = 2;
UPDATE student SET city = 'Lahore' WHERE student_id = 4;
UPDATE student SET city = 'Layyah' WHERE student_id = 7;

-- use of decimal and float?

-- Bulk Insert using Kaggle dataset
create table student_performance (
    gender VARCHAR(10),
    race_ethnicity VARCHAR(20),
    parental_education VARCHAR(50),
    lunch VARCHAR(20),
    test_prep_course VARCHAR(20),
    math_score INT,
    reading_score INT,
    writing_score INT
);

Bulk insert student_performance from 'C:\Users\anam.fatima\Desktop\Student_Info\StudentsPerformance.csv' with
(fieldterminator = ',', rowterminator = '0x0a', firstrow=2);

delete from student where student_id = 6;

------------------------------------------------------------------------------------------------------------------------------------
--------------------------------------------------------- DML Triggers--------------------------------------------------------------
------------------------------------------------------------------------------------------------------------------------------------

USE Student_Information;
-- DML AFTER TRIGGERS --

-- 1. After Insert
create or alter trigger tr_StudentInsertion
on student after insert
as
begin
	Insert into student_audit (student_id, operation_type)
	select student_id, 'Insert' from inserted;
	print 'Student is inserted successfully'
end

insert into student (student_id, first_name, second_name, dob, class_id, gender, city) values (8, 'Zahra', 'Ali', '2004-11-10', 1, 'F', 'Layyah');

select * from student_audit;

-- 2. After Update
create or alter trigger tr_StudentUpdation
on student after update
as
begin
	Insert into student_audit (student_id, operation_type)
	select student_id, 'Update' from inserted;
	print 'Student is updated successfully'
end

update student set city='Multan' where student_id = 8;
select * from student_audit;

-- 3. After Delete
create or alter trigger tr_StudentDeletion
on student after delete
as
begin
	insert into student_audit (student_id, operation_type)
    select student_id, 'Delete' from deleted;
	print 'Student is deleted successfully'
end

delete from student where student_id = 8;
select * from student_audit;

-- DML INSTEAD OF TRIGGERS --

-- 1. Instead of Insert

-- Allows insertion only if subject_name starts from Capital letter
create or alter trigger tr_SubjectInsteadOfInsertion
on subjects instead of insert
as
begin
	insert into subjects select subject_id, subject_name, subject_type
    from inserted
    WHERE ASCII(LEFT(subject_name, 1)) BETWEEN 65 AND 90;
end;

insert into subjects values(106, 'punjabi', 'Language'); -- This won't add
select * from subjects;
insert into subjects values(106, 'Punjabi', 'Language'); -- This would add
select * from subjects;

-- 2. Instead of Update 

-- Prevent updating class  
create or alter trigger tr_ClassInsteadOfUpdation
on class instead of update
as
begin
	print 'Class data can not be updated. It should be given once only.'
end;

update class set class_name='C13' where class_id=3;

-- 2. Instead of Delete 

-- Prevent deleting student
create or alter trigger tr_StudentInsteadOfDeletion
on student instead of delete
as
begin
	print 'You are not authorized to delete a student'
end;

delete from student where student_id = 1;
select * from student;

-- checking triggers using sp_helptext
sp_helptext tr_StudentInsteadOfDeletion;
