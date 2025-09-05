USE Student_Information;

-- Select Queries
SELECT * from student;
SELECT * from class;
SELECT * from Enrollments;
SELECT * from subjects;
SELECT * from Attendance;
SELECT * from student_audit;

-- Select some columns
SELECT student_id,first_name FROM student;

-- select with where
SELECT student_id,first_name FROM student WHERE first_name='Ayesha';
SELECT * FROM student WHERE first_name='Anam';
SELECT * FROM student WHERE first_name LIKE 'A%'; -- Can't use where here

-- descending order sort
SELECT * FROM student ORDER BY dob DESC;

-- Using Operators
SELECT * from student where dob BETWEEN '2004-1-1' AND '2006-1-1';
SELECT TOP 2 * FROM subjects;
SELECT TOP 50 PERCENT * FROM Attendance
SELECT DISTINCT status FROM Attendance;
SELECT * FROM class WHERE class_name IN ('A10', 'B7', 'C1');
SELECT * FROM class WHERE class_name NOT IN ('A10', 'B7', 'C1');

-- Applying aggregate functions
SELECT max(dob) as DOB FROM student;
SELECT min(dob) as DOB FROM student;
SELECT count(enrollment_date) as EnrolledDate FROM Enrollments;
SELECT distinct(class_id) FROM student;

-- Using Group By
SELECT attendance_date, count(status) FROM Attendance GROUP BY attendance_date;

-- Using Group By with WHERE and HAVING
SELECT attendance_date, count(*) FROM Attendance where status='A' GROUP BY attendance_date;
SELECT attendance_date, count(*) AS absent_count FROM Attendance WHERE status = 'A' GROUP BY attendance_date HAVING COUNT(*) > 1;

-- Cube and Roll Up
SELECT city,gender,COUNT(*) AS Total_Students FROM student GROUP BY CUBE(city,gender);
SELECT city, gender, COUNT(*) AS Total_Students FROM student GROUP BY city, gender WITH CUBE;
SELECT city,gender,COUNT(*) AS Total_Students FROM student GROUP BY ROLLUP(city,gender);
SELECT city, gender, COUNT(*) AS Total_Students FROM student GROUP BY city, gender WITH ROLLUP;

-- GROUPING 
SELECT city,gender,COUNT(*) AS Total_Students FROM student GROUP BY GROUPING SETS ((city,gender),
city,gender,()) ORDER BY  GROUPING(city), GROUPING(gender);

-- GROUP BY AND UNION INSTEAD OF GROUPING

SELECT city,gender,COUNT(*) AS Total_Students FROM student GROUP BY city,gender UNION ALL
SELECT city,NULL,COUNT(*) AS Total_Students FROM student GROUP BY city  UNION ALL
SELECT NULL,gender,COUNT(*) AS Total_Students FROM student GROUP BY gender  UNION ALL
SELECT NULL,NULL,COUNT(student_id) AS Total_Students FROM student;

-- Sub Queries

-- 1. Select student of smallest class id (scalar and self-contained)
select * from student where class_id = (select min(class_id) from class);

-- 2. Students that are in class having more than one student (multi valued and self-contained)
select * from student where class_id in (select class_id from student group by class_id having count(class_id) > 1);

-- 3. Students with more than 1 attendance entry (multi valued and correlated)
select * from student s where 
(select count(*) from Attendance a where a.student_id = s.student_id)>1;

-- Views
create view vw_EnrollmentReport as  
select e.student_id, s.first_name, s.second_name, c.class_name, e.enrollment_date, e.total_marks, e.grade
from Enrollments e join student s on e.student_id = s.student_id join
class c on s.class_id = c.class_id;

select * from vw_EnrollmentReport;

create view vw_AttendanceStatus as
select a.student_id, s.first_name, s.second_name, a.attendance_date, a.status
from Attendance a JOIN student s on a.student_id = s.student_id;

select * from vw_AttendanceStatus;
-- Joins

-- 1. Inner join 
-- only the classes that have students enrolled in it
insert into class values ('D1');
select  s.student_id, c.class_id, c.class_name from class c join student s on c.class_id = s.class_id;

-- 2. Left Join
-- All the classes even those having no students
select  s.student_id, c.class_id, c.class_name from class c left join student s on c.class_id = s.class_id;

select * from student;
select * from class;
-- 3. Right Join
-- All the students even those having no class (No such student)
select s.student_id, c.class_id, c.class_name from class c right join student s on c.class_id = s.class_id;

-- 4. Full Outer Join
-- returns all classes and all students
select s.student_id, c.class_id, c.class_name from student s full outer join class c on s.class_id = c.class_id;

-- 5. Self join
-- list pair of students who are in same class
select s1.student_id,s1.first_name, s2.student_id,s2.first_name, s1.class_id from student s1 join student s2 on s1.class_id = s2.student_id;

-- list pair of students who are in same class but ignoring the self pair
select s1.student_id,s1.first_name, s2.student_id,s2.first_name, s1.class_id from student s1 
join student s2 on s1.class_id = s2.student_id where s1.student_id <> s2.student_id;

-- Custom Sort
-- Order by month of DOB in Student
select student_id, first_name, DATENAME(Month, [DOB]) as Month_name, Month([DOB]) as Month_number  
from student order by Month([DOB]);
------------------------ Complex Interview Queries Section --------------------------------------------------------------

-- Copy all rows of one table to another
select * into student_demo from student;
select * from student_demo;
drop table student_demo;

-- Copy all columns of one table to another
select * into student_demo from student where 0<>0;
select * from student_demo;
drop table student_demo;

-- Display first and last record
select * from student where student_id = (Select min(student_id) from student);
select * from student where student_id = (Select max(student_id) from student);

-- Retrieve last 3 records from table
select top 3 * from student order by student_id desc;

-- Display even records
select * from student where student_id % 2 = 0;

-- Display odd records
select * from student where student_id % 2 = 1;

-- Class wise most recently born student
select class_id, first_name, dob from student where dob in
(select min(dob) from student group by class_id) order by class_id;

-- Class wise most oldest student
select class_id, first_name, dob from student where dob in
(select max(dob) from student group by class_id) order by class_id;

-- Class wise Student Count
select class_id, count(*) as [Total Students] from student group by class_id;

-- Class and gender wise Student Count
select class_id, gender, count(*) as [Total Students] from student group by class_id,gender;

-- Number of Enrollments per month in descending order
Select YEAR(enrollment_date), DATENAME(month, enrollment_date) as MonthNumber, count(*) as [Total Enrollments]
from Enrollments group by YEAR(enrollment_date), DATENAME(month, enrollment_date);

Select DATENAME(month, enrollment_date) as MonthName, count(*) as [Total Enrollments]
from Enrollments group by DATENAME(month, enrollment_date);

-- Students whose class id is 1 and have atleast 2 present

select s.student_id, s.first_name from student s
where s.class_id = 3 and s.student_id IN (
    select student_id from Attendance
    GROUP BY student_id having COUNT(*) >= 2
);

-- students having same first and last name 
select first_name, second_name, COUNT(*) as duplicate_count
from student group by first_name, second_name having COUNT(*) > 1;

-- 5 students with odd number as ID
select top 5 * from student where student_id % 2 = 1;

-- SQL query to get quarter from date
select * , DATEPART(QUARTER, dob) as Quarter from student;

-- Select Into statement

-- Selecting the whole table
select * into student_backup from student;

select * from student_backup;
drop table student_backup;

-- Selecting only some columns
select student_id, first_name, second_name, dob into student_backup from student;

select * from student_backup;
drop table student_backup;

-- Selecting only some rows
select * into student_backup from student where student_id % 2 = 1;

select * from student_backup;
drop table student_backup;

-- Using join to select from multiple tables
select A.*, B.class_name into student_backups from student A join class B on A.class_id = B.class_id;

select * from student_backups;
drop table student_backup;

-- Insert Into statement

-- using select to create empty data structure
select * into student_backup from student where 1=1;
select * from student_backup;
-- inserting odd rows first
insert into student_backup select * from student where student_id % 2 = 1;
select * from student_backup;

-- inserting even rows then
insert into student_backup select * from student where student_id % 2 = 0;
select * from student_backup;

-- inserting 2 columns only , the rest will be null
begin transaction
insert into student_backup (student_id, first_name, dob) select student_id, first_name, dob from student;
select * from student_backup;

rollback transaction;

-- String functions in SQL
-- returning ASCII of character
print ASCII('D');

-- returning character of ASCII
print CHAR(90);

-- removing blank spaces on left side
print LTRIM('      Hello');

-- removing blank spaces on right side
print RTRIM('      Hello       ');

-- converting in lower case
print LOWER('Anam');

-- converting in upper case
print UPPER('Anam');

-- printing the reverse
print REVERSE('Anam');

-- Finding length 
print LEN('Anam fatima');

-- Using string function and loop to print alphabets in reverse order
declare @start int
set @start = 90;
while(@start>=65)
begin
	print CHAR(@start);
	set @start = @start - 1
end

--Merge Statements in SQL

-- creating a new target table from student table using select into
select * into target_table from student where student_id % 2 = 1;
select * from target_table;

update target_table set gender = 'F' where student_id IN (7 , 9);
insert into target_table values (15,'Laraib','Ahsan','2009-08-17',3,'Lahore','F');
select * from target_table;


-- Applying merge
merge target_table as t 
using student as s on t.student_id = s.student_id
when matched then
	update set t.first_name = s.first_name, t.second_name = s.second_name,
    t.dob = s.dob, t.class_id = s.class_id, t.gender = s.gender, t.city = s.city
when not matched by target then
	insert (student_id, first_name, second_name, dob, class_id, gender, city)
    values (s.student_id, s.first_name, s.second_name, s.dob, s.class_id, s.gender, s.city)
when not matched by source then
	DELETE;

select * from target_table;


------------------------------------------------------------------------------------------------------------------------------------
--------------------------------------------------------- Functions ---------------------------------------------------------------
------------------------------------------------------------------------------------------------------------------------------------

-------------------------- Scalar Functions -------------------------

-- 1. Total number of student
create function fn_TotalStudents() returns int
as
begin
    declare @count INT;
    select @count = COUNT(*) from student;
    return @count;
end;

select dbo.fn_TotalStudents() as [Total Students];

-- 2. Returns age based on given student id
create function fn_AgeofStudents(@studentId int) 
returns int
as
begin
    declare @age INT;
    select @age = DATEDIFF(YEAR, dob, GETDATE()) from student where student_id = @studentId;
    return @age;
end

select dbo.fn_AgeofStudents(3) as [Age];

-- 3. Returns full name given student id
create function fn_FullNameOfStudents(@studentId int) 
returns varchar(100)
as
begin
    declare @fullname varchar(100);
    select @fullname = first_name + ' ' + second_name from student where student_id = @studentId;
    return @fullname;
end

select dbo.fn_FullNameOfStudents(3) as [Full Name];

-- 4. Return message based on grade
create function fn_GradeRemarks(@totalMarks int) 
returns varchar(20)
as
begin
    declare @message varchar(20);
	if @totalMarks >= 70
	begin
		set @message = 'Excellent'
	end
    else if @totalMarks >= 50
	begin
		set @message = 'Good'
	end
	else
	begin
		set @message = 'Try Harder'
	end
    return @message;
end

select dbo.fn_GradeRemarks((select total_marks from enrollments where student_id = 1 and class_id = 1)) as Remarks;

-------------------------- Inline table Valued Functions -------------------------
-- 1. All students in a given class
create function fn_StudentsFromClassId (@classId INT)
returns table
as return (
	select * from student where class_id = @classId)

select * from dbo.fn_StudentsFromClassId(1);

-- 2. All students of a specific gender
create function fn_StudentsFromGender(@gender CHAR(1))
returns table
as return (
	select * from student where gender = @gender)

select * from dbo.fn_StudentsFromGender('F');

-------------------------- Multi Statement table Valued Functions -------------------------
-- All students with given attendance entries
create function fn_StudentsWithMinAttendance(@MinCount INT)
returns @Result table (
    student_id INT, attendance_count INT
)
as
begin
    insert into @Result select student_id, COUNT(*) AS attendance_count
    from Attendance GROUP BY student_id
    having COUNT(*) >= @MinCount;
    RETURN;
end

select * from fn_StudentsWithMinAttendance


------------------------------------------------------------------------------------------------------------------------------------
--------------------------------------------------------- Stored Procedures---------------------------------------------------------
------------------------------------------------------------------------------------------------------------------------------------

-- Using the DataBase
use Student_Information;

-- Displaying all the students with thier class names
create proc spStudentNamesWithClass
as 
begin
	select student_id, first_name, second_name, s.class_id, class_name
	from student s join class c
	on s.class_id = c.class_id;
end;

exec spStudentNamesWithClass;

-- Fetch students from a specific class and gender
alter proc spStudentWithClassAndGender
@ClassId int, @Gender CHAR(1) 
as
begin
	select student_id, first_name, second_name, s.class_id, class_name, gender
	from student s join class c
	on s.class_id = c.class_id where s.class_id = @ClassId
	and gender=@Gender;
end;

exec spStudentWithClassAndGender 1, "F";

-- Count Students in given Class
create proc spStudentCountInClass
@ClassId int, @Total int output
as
begin
	select @Total = count(*) from student where class_id = @ClassId;
end;

declare @TotalCount int;
exec spStudentCountInClass 1, @TotalCount OUTPUT;
print 'Total Students: ' + cast(@TotalCount as varchar);

-- Insert a new subject encrypted
create proc spInsertNewSubject
@SubjectId int, @SubjectName Varchar(50), @SubjectType Varchar(20)
With Encryption
as
begin
	insert into subjects values (@SubjectId, @SubjectName, @SubjectType);
end;

spInsertNewSubject 105, 'Physics', 'Science';

-- Using system procedure to see the inner details of procedure
sp_helptext spStudentNamesWithClass;
sp_helptext spStudentCountInClass;
sp_helptext spInsertNewSubject; -- Can't show here


------------------------------------------------------------------------------------------------------------------------------------
--------------------------------------------------------- TCL ----------------------------------------------------------------------
------------------------------------------------------------------------------------------------------------------------------------

-- Inserting student must enroll in Enrollments
-- Either both succeed or none

begin transaction;
-- Insert new student
	insert into student (student_id, first_name, second_name, dob, class_id, gender, city)
	values (9, 'Ali', 'Raza', '2006-09-12', 1, 'M', 'Multan');

	-- Enroll the student in the same class
	insert into Enrollments (student_id, class_id, enrollment_date, total_marks, grade)
	values (9, 1, GETDATE(), 0, 'F');

	select * from student;

-- In another connection
-- set transaction isolation level read committed;

commit transaction;


-- Transferring students update enrollment table
begin transaction;
	update student set class_id = 2 where student_id = 3;
	update enrollments set class_id = 2 where student_id = 3;
commit transaction;

select * from student;
select *  from enrollments;

-- Transaction with try catch
-- Trying to insert in students
begin try
	begin transaction;
		insert into student (student_id, first_name, dob, class_id)
		values (10, 'Zara', '2007-11-11', 99); -- invalid class_id
	commit transaction;
end try
begin catch
	Select ERROR_NUMBER()  as [Error Number], ERROR_SEVERITY() as severity, ERROR_STATE() as state, ERROR_LINE() as [line number],
	ERROR_MESSAGE() as message;
	rollback transaction;
end catch

-- Transaction with try catch in a procedure
-- Update city of a student. Rolls back if city does not exist.

create or alter proc spUpdateStudentCity
@StudentId INT
as begin 
	begin try
		begin transaction;
			update student set city = 'Lahore' where student_id = @StudentId;
			if @@ROWCOUNT = 0
			begin 
				-- throw error_num, message, state
				throw 50001, 'Student ID does not exist.', 1;
			end
			print 'City Updated successfully';
		commit transaction;
	end try
	begin catch
		print ERRoR_MESSAGE();
		rollback transaction;
	end catch
end

spUpdateStudentCity 37;
select * from student;
