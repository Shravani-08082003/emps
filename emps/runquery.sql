-- 1. Department Table
CREATE TABLE Department (
    Dept_ID INT PRIMARY KEY,
    Dept_Name VARCHAR(50) NOT NULL,
    CONSTRAINT CHK_Dept_ID CHECK (Dept_ID > 0) -- Cannot start with zero
);

-- 2. Grade_Master Table 
-- (Created before Employee so it can be referenced)
CREATE TABLE Grade_Master (
    Grade_Code VARCHAR(2) PRIMARY KEY,
    Description VARCHAR(10) NOT NULL,
    Min_Salary INT NOT NULL,
    Max_Salary INT NOT NULL
);

-- 3. Employee Table
CREATE TABLE Employee (
    Emp_ID VARCHAR(6) PRIMARY KEY,
    Emp_First_Name VARCHAR(25) NOT NULL,
    Emp_Last_Name VARCHAR(25),
    Emp_Date_of_Birth DATE NOT NULL,
    Emp_Date_of_Joining DATE NOT NULL,
    Emp_Dept_ID INT,
    Emp_Grade VARCHAR(2) NOT NULL,
    Emp_Designation VARCHAR(50),
    Emp_Basic INT NOT NULL,
    Emp_Gender VARCHAR(1) NOT NULL,
    Emp_Marital_Status VARCHAR(1) NOT NULL,
    Emp_Home_Address VARCHAR(100),
    Emp_Contact_Num VARCHAR(15),

    -- Foreign Key Constraints
    CONSTRAINT FK_Emp_Dept FOREIGN KEY (Emp_Dept_ID) REFERENCES Department(Dept_ID),
    CONSTRAINT FK_Emp_Grade FOREIGN KEY (Emp_Grade) REFERENCES Grade_Master(Grade_Code),

    -- Business Rules & Constraints
    CONSTRAINT CHK_Emp_ID CHECK (Emp_ID NOT LIKE '0%'), -- Cannot start with zero
    CONSTRAINT CHK_Emp_Gender CHECK (Emp_Gender IN ('M', 'F')),
    CONSTRAINT CHK_Emp_Age CHECK (DATEDIFF(YEAR, Emp_Date_of_Birth, Emp_Date_of_Joining) >= 18 
                                  AND DATEDIFF(YEAR, Emp_Date_of_Birth, GETDATE()) <= 58),
    CONSTRAINT CHK_Joining_Date CHECK (Emp_Date_of_Joining > Emp_Date_of_Birth)
);

-- 4. User_Master Table
CREATE TABLE User_Master (
    UserID VARCHAR(6) PRIMARY KEY,
    UserName VARCHAR(15) NOT NULL,
    UserPassword VARCHAR(50) NOT NULL,
    UserType VARCHAR(2) NOT NULL,
    
    CONSTRAINT CHK_UserName_Length CHECK (LEN(UserName) >= 8)
);


-- 1. Populate Departments (4 Records)
INSERT INTO Department (Dept_ID, Dept_Name) VALUES 
(101, 'Information Technology'),
(102, 'Human Resources'),
(103, 'Finance'),
(104, 'Operations');

-- 2. Populate Grade_Master (Required for Employee Foreign Key)
INSERT INTO Grade_Master (Grade_Code, Description, Min_Salary, Max_Salary) VALUES 
('M1', 'Associate', 300000, 600000),
('M2', 'Senior', 600001, 1000000),
('M3', 'Lead', 1000001, 1500000),
('M4', 'Manager', 1500001, 2200000),
('M5', 'Sr. Mgr', 2200001, 3500000),
('M6', 'AVP', 3500001, 5000000),
('M7', 'VP', 5000001, 8000000);

-- 3. Populate Employees (40 Records with Indian Nomenclature)
-- Note: IDs start with 100+ to satisfy the "Cannot start with Zero" check.
-- Dates are set to ensure Age >= 18 at Joining and currently <= 58.

INSERT INTO Employee (Emp_ID, Emp_First_Name, Emp_Last_Name, Emp_Date_of_Birth, Emp_Date_of_Joining, Emp_Dept_ID, Emp_Grade, Emp_Designation, Emp_Basic, Emp_Gender, Emp_Marital_Status, Emp_Home_Address, Emp_Contact_Num) VALUES 
('10001', 'Aarav', 'Sharma', '1985-04-12', '2010-06-15', 101, 'M5', 'Senior Manager', 2300000, 'M', 'M', '12, MG Road, Bangalore', '9876543210'),
('10002', 'Vihaan', 'Verma', '1990-08-22', '2015-01-10', 101, 'M3', 'Tech Lead', 1200000, 'M', 'S', '45, Indiranagar, Bangalore', '9898989898'),
('10003', 'Aditi', 'Gupta', '1995-11-05', '2018-03-01', 102, 'M2', 'HR Executive', 700000, 'F', 'S', '88, GK-1, New Delhi', '9123456789'),
('10004', 'Diya', 'Singh', '1988-02-14', '2012-07-20', 103, 'M4', 'Finance Manager', 1600000, 'F', 'M', 'Park Street, Kolkata', '9988776655'),
('10005', 'Arjun', 'Kumar', '1992-06-30', '2016-09-12', 104, 'M2', 'Ops Analyst', 650000, 'M', 'M', 'Sector 17, Chandigarh', '9000011111'),
('10006', 'Sai', 'Patel', '1983-01-15', '2008-05-25', 101, 'M6', 'AVP Engineering', 3600000, 'M', 'M', 'Navrangpura, Ahmedabad', '9876512345'),
('10007', 'Ishaan', 'Reddy', '1996-09-10', '2019-11-04', 101, 'M1', 'Software Engineer', 450000, 'M', 'S', 'Banjara Hills, Hyderabad', '9123412345'),
('10008', 'Ananya', 'Rao', '1994-03-22', '2017-02-15', 103, 'M2', 'Accountant', 680000, 'F', 'S', 'Jubilee Hills, Hyderabad', '9988007766'),
('10009', 'Karthik', 'Nair', '1989-12-05', '2014-08-01', 101, 'M3', 'DevOps Lead', 1300000, 'M', 'M', 'MG Road, Kochi', '9876598765'),
('10010', 'Lakshmi', 'Menon', '1991-07-18', '2015-10-10', 102, 'M3', 'HR Business Partner', 1100000, 'F', 'M', 'Vellayambalam, Trivandrum', '9090909090'),
('10011', 'Rohan', 'Iyer', '1998-05-20', '2021-06-01', 101, 'M1', 'Junior Developer', 350000, 'M', 'S', 'Mylapore, Chennai', '8888888888'),
('10012', 'Priya', 'Chatterjee', '1993-10-12', '2016-04-15', 104, 'M2', 'Logistics Coord', 720000, 'F', 'M', 'Salt Lake, Kolkata', '7777777777'),
('10013', 'Rahul', 'Banerjee', '1987-09-09', '2011-01-20', 103, 'M4', 'Senior Auditor', 1700000, 'M', 'M', 'Howrah, Kolkata', '9999911111'),
('10014', 'Sita', 'Das', '1995-02-28', '2017-07-01', 101, 'M2', 'QA Engineer', 620000, 'F', 'S', 'Bhubaneswar, Odisha', '8888822222'),
('10015', 'Vikram', 'Bose', '1982-11-11', '2005-09-15', 101, 'M7', 'VP Technology', 5500000, 'M', 'M', 'Whitefield, Bangalore', '9876500000'),
('10016', 'Neha', 'Joshi', '1997-04-05', '2020-01-10', 102, 'M1', 'Recruiter', 400000, 'F', 'S', 'Kothrud, Pune', '9876554321'),
('10017', 'Amit', 'Kulkarni', '1990-12-30', '2014-03-25', 101, 'M3', 'System Architect', 1400000, 'M', 'M', 'Shivajinagar, Pune', '9191919191'),
('10018', 'Pooja', 'Deshmukh', '1994-08-15', '2018-05-05', 103, 'M2', 'Tax Consultant', 850000, 'F', 'M', 'Dadar, Mumbai', '9292929292'),
('10019', 'Imran', 'Khan', '1986-06-20', '2012-09-01', 104, 'M5', 'Operations Head', 2400000, 'M', 'M', 'Bandra, Mumbai', '9393939393'),
('10020', 'Zoya', 'Ahmed', '1999-01-10', '2022-07-15', 101, 'M1', 'Trainee', 320000, 'F', 'S', 'Colaba, Mumbai', '9494949494'),
('10021', 'John', 'Fernandez', '1992-05-25', '2015-11-20', 101, 'M2', 'UI Designer', 750000, 'M', 'S', 'Panjim, Goa', '9595959595'),
('10022', 'Maria', 'DSouza', '1995-09-08', '2019-02-01', 102, 'M1', 'HR Admin', 380000, 'F', 'S', 'Margao, Goa', '9696969696'),
('10023', 'Manpreet', 'Kaur', '1993-03-14', '2016-06-10', 103, 'M2', 'Financial Analyst', 900000, 'F', 'M', 'Model Town, Ludhiana', '9797979797'),
('10024', 'Gurpreet', 'Dhillon', '1988-11-22', '2013-04-05', 104, 'M4', 'Supply Chain Mgr', 1900000, 'M', 'M', 'Amritsar, Punjab', '9000090000'),
('10025', 'Suresh', 'Yadav', '1991-02-18', '2014-08-20', 101, 'M3', 'Database Admin', 1250000, 'M', 'M', 'Patna, Bihar', '8000080000'),
('10026', 'Ritu', 'Mishra', '1996-06-05', '2021-01-15', 101, 'M1', 'Java Developer', 420000, 'F', 'S', 'Varanasi, UP', '7000070000'),
('10027', 'Vivek', 'Tiwari', '1989-09-30', '2011-12-01', 103, 'M3', 'Cost Accountant', 1350000, 'M', 'M', 'Lucknow, UP', '6000060000'),
('10028', 'Siddharth', 'Malhotra', '1994-01-25', '2017-05-10', 101, 'M2', 'Network Engineer', 800000, 'M', 'S', 'Gurgaon, Haryana', '5000050000'),
('10029', 'Kavita', 'Kapoor', '1990-10-10', '2015-09-20', 102, 'M3', 'Talent Acquisition', 1150000, 'F', 'M', 'Noida, UP', '9911991199'),
('10030', 'Rajesh', 'Saxena', '1985-07-07', '2009-11-11', 104, 'M5', 'Facilities Mgr', 2300000, 'M', 'M', 'Jaipur, Rajasthan', '8822882288'),
('10031', 'Meera', 'Bhatt', '1998-12-12', '2022-03-01', 101, 'M1', 'Support Engineer', 310000, 'F', 'S', 'Udaipur, Rajasthan', '7733773377'),
('10032', 'Nikhil', 'Mehta', '1993-05-05', '2016-10-25', 103, 'M2', 'Payroll Specialist', 700000, 'M', 'S', 'Surat, Gujarat', '6644664466'),
('10033', 'Jinal', 'Shah', '1995-08-18', '2018-04-15', 101, 'M2', 'Frontend Dev', 950000, 'F', 'M', 'Vadodara, Gujarat', '5555544444'),
('10034', 'Rakesh', 'Jain', '1987-03-30', '2010-06-05', 104, 'M4', 'Procurement Mgr', 1800000, 'M', 'M', 'Indore, MP', '9988112233'),
('10035', 'Sonal', 'Agarwal', '1992-11-15', '2015-02-20', 102, 'M2', 'HR Generalist', 780000, 'F', 'S', 'Bhopal, MP', '8877665544'),
('10036', 'Deepak', 'Chopra', '1991-04-20', '2014-07-10', 101, 'M3', 'Security Analyst', 1280000, 'M', 'M', 'Shimla, HP', '7766554433'),
('10037', 'Preeti', 'Saini', '1997-09-25', '2020-12-01', 103, 'M1', 'Jr Accountant', 360000, 'F', 'S', 'Dehradun, Uttarakhand', '6655443322'),
('10038', 'Manoj', 'Rawat', '1989-01-05', '2013-05-15', 104, 'M3', 'Transport Lead', 1100000, 'M', 'M', 'Ranchi, Jharkhand', '5544332211'),
('10039', 'Kiran', 'Bisht', '1994-06-12', '2017-09-20', 101, 'M2', 'Tester', 690000, 'F', 'M', 'Nainital, UK', '4433221100'),
('10040', 'Vinod', 'Negi', '1984-12-25', '2007-03-10', 101, 'M6', 'Delivery Head', 3800000, 'M', 'M', 'Mussoorie, UK', '3322110099');


-- 4. Populate User_Master (Admin and Regular Users)
-- Constraints: UserID (6 chars), UserName (min 8 chars), UserType (Admin/Regular)

INSERT INTO User_Master (UserID, UserName, UserPassword, UserType) VALUES 
('USR001', 'amit_admin', 'Admin@12345', 'AD'), -- Admin/Supervisor
('USR002', 'priya_hr', 'Priya#2026', 'RE'),    -- Regular User
('USR003', 'rahul_fin_mgr', 'Pass_Rahul99', 'RE'), -- Regular User
('USR004', 'sneha_ops_lead', 'Sneha@Ops!88', 'RE');    -- Regular User

