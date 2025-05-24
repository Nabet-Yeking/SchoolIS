CREATE TABLE Account (
  account_id varchar(255) PRIMARY KEY NOT NULL,
  uesrname varchar(255) NOT NULL,
  password_ varchar(255) NOT NULL,
  role_ varchar(100) NOT NULL
);

CREATE TABLE Employee(
	employeeID varchar(255) PRIMARY KEY NOT NULL,
	account_id varchar(255),
	firstName varchar(255) NOT NULL,
	middleName varchar(255) NOT NULL,
	lastName varchar(255) NOT NULL,
	gender varchar(255) NOT NULL,
	address_ varchar(255) NOT NULL,
	phoneNumber varchar(20) NOT NULL,
	email varchar(255) DEFAULT NULL,
	role_ varchar(50) NOT NULL,
	date_of_birth date NOT NULL,
	date_of_join date NOT NULL,
	created_at DATETIME DEFAULT GETDATE() NOT NULL,
	FOREIGN KEY (account_id) REFERENCES Account(account_id) ON DELETE SET NULL
);

CREATE TABLE StudentParent (
	parentID varchar(255) PRIMARY KEY NOT NULL,
	firstName varchar(100) NOT NULL,
	middleName Varchar(100) NOT NULL,
	lastName varchar(100) NOT NULL,
	Address_ varchar(100) NOT NULL,
	gender varchar(50) NOT NULL,
	PhoneNumber varchar(20) NOT NULL,
	Email varchar(100) NOT NULL,
	created_at DATETIME DEFAULT GETDATE() NOT NULL
);

CREATE TABLE Student(
	studentID varchar(255) PRIMARY KEY NOT NULL,
	accountID varchar(255),
	parentID varchar(255),
	firstName varchar(255) NOT NULL,
	middleName varchar(255) NOT NULL,
	lastName varchar(255) NOT NULL,
	gender varchar(255) NOT NULL,
	address_ varchar(255) NOT NULL,
	phoneNumber varchar(20) DEFAULT NULL,
	date_of_birth date NOT NULL,
	date_of_join date DEFAULT NULL,
	createdAt DATETIME DEFAULT GETDATE() NOT NULL,
	FOREIGN KEY (accountID) REFERENCES Account(account_id) ON DELETE SET NULL,
	FOREIGN KEY (parentID) REFERENCES StudentParent(parentID) ON DELETE SET NULL
);

CREATE TABLE Grade(
	gradelevel int PRIMARY KEY NOT NULL
);

CREATE TABLE Classroom(
	classroomID int IDENTITY(1,1) PRIMARY KEY NOT NULL,
	sectionName char NOT NULL,
	gradelevel int NOT NULL,
	FOREIGN KEY (gradelevel) REFERENCES Grade(gradelevel)
);

CREATE TABLE ClassSubject(
	classsubjectID int IDENTITY(1,1) PRIMARY KEY NOT NULL,
	subjectName varchar(100) NOT NULL,
	gradelevel int NOT NULL,
	description_ text NOT NULL,
	FOREIGN KEY (gradelevel) REFERENCES Grade(gradelevel)
);

CREATE TABLE TeachingClassroom(
	teachingclassroomID int IDENTITY(1,1) PRIMARY KEY NOT NULL,
	classroomID int NOT NULL,
	employeeID varchar(255) NOT NULL,
	classsubjectID int NOT NULL,
	FOREIGN KEY (classroomID) REFERENCES Classroom(classroomID),
	FOREIGN KEY (employeeID) REFERENCES Employee(employeeID),
	FOREIGN KEY (classsubjectID) REFERENCES ClassSubject(classsubjectID)
);

CREATE TABLE ClassroomStudent(
	classroomstudentID int IDENTITY(1,1) PRIMARY KEY NOT NULL,
	studentID varchar(255) NOT NULL,
	classroomID int NOT NULL,
	FOREIGN KEY (classroomID) REFERENCES Classroom(classroomID),
	FOREIGN KEY (studentID) REFERENCES Student(studentID)
);

CREATE TABLE StudentMarkList(
	classroomstudentID int NOT NULL,
	classsubjectID int NOT NULL,
	assesmentResult float NOT NULL,
	projectResult float NOT NULL,
	midExam float NOT NULL,
	finalExam float Not NUll
	FOREIGN KEY (classroomstudentID) REFERENCES ClassroomStudent(classroomstudentID),
	FOREIGN KEY (classsubjectID) REFERENCES ClassSubject(classsubjectID)
);

CREATE TABLE BabysitterClassroom (
	employeeID varchar(255) NOT NULL,
	classroomID int NOT NULL
	FOREIGN KEY (classroomID) REFERENCES Classroom(classroomID),
	FOREIGN KEY (employeeID) REFERENCES Employee(employeeID)
);

CREATE TABLE Message_ (
	massegeID int PRIMARY KEY IDENTITY(1,1) NOT NULL, -- INDENTITY(seed,Increments)
	employeeID varchar(255) NOT NULL,
	studentID varchar(255) NOT NULL,
	messageText text NOT NULL,
	readStatus int DEFAULT 0,
	sendDate DATETIME DEFAULT GETDATE() NOT NULL,
	FOREIGN KEY (employeeID) REFERENCES Employee(employeeID),
	FOREIGN KEY (studentID) REFERENCES Student(studentID)
);

CREATE TABLE Resource_ (
	resouceID int PRIMARY KEY IDENTITY(1,1) NOT NULL,
	subjectID int DEFAULT NULL,
	resouceFilePath varchar(255) DEFAULT NULL,
	role_ varchar(100) NOT NULL,
	FOREIGN KEY (subjectID) REFERENCES ClassSubject(classsubjectID)
);

CREATE TABLE StudentDailyActivity (
	classroomID int NOT NULL,
	subjectID int NOT NULL,
	activity text DEFAULT NULL,
	reportedAt DATETIME DEFAULT GETDATE() NOT NULL,
	FOREIGN KEY (subjectID) REFERENCES ClassSubject(classsubjectID),
	FOREIGN KEY (classroomID) REFERENCES Classroom(ClassroomID)
);

CREATE TABLE Announcement (
  announcementID int PRIMARY KEY IDENTITY(1,1) NOT NULL,
  subject_ varchar(255) NOT NULL,
  body text NOT NULL,
  post_date DATETIME DEFAULT GETDATE() NOT NULL
);