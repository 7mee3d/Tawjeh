USE LibraryDB;
GO


CREATE TABLE People (
    PersonID    INT           IDENTITY (1, 1) PRIMARY KEY,
    FirstName   VARCHAR (50)  NOT NULL,
    LastName    VARCHAR (50)  NOT NULL,
    DateOfBirth DATE         ,
    Email       VARCHAR (100) NOT NULL,
    Phone       VARCHAR (20) ,
    Address     VARCHAR (200)
);

ALTER TABLE People
    ADD CONSTRAINT uq_people_email UNIQUE (Email);


CREATE TABLE Employees (
    EmployeeID INT             IDENTITY (1, 1) PRIMARY KEY,
    PersonID   INT             NOT NULL,
    ManagerID  INT            ,
    JobTitle   VARCHAR (50)    NOT NULL,
    Salary     DECIMAL (10, 2) NOT NULL,
    HireDate   DATE            NOT NULL,
    LeaveDate  DATE           
);

ALTER TABLE Employees
    ADD CONSTRAINT uq_employees_person UNIQUE (PersonID);

ALTER TABLE Employees
    ADD CONSTRAINT fk_employees_person FOREIGN KEY (PersonID) REFERENCES People (PersonID);

ALTER TABLE Employees
    ADD CONSTRAINT fk_employees_manager FOREIGN KEY (ManagerID) REFERENCES Employees (EmployeeID);


CREATE TABLE Members (
    MemberID INT  IDENTITY (1, 1) PRIMARY KEY,
    PersonID INT  NOT NULL,
    JoinDate DATE NOT NULL
);

ALTER TABLE Members
    ADD CONSTRAINT uq_members_person UNIQUE (PersonID);

ALTER TABLE Members
    ADD CONSTRAINT fk_members_person FOREIGN KEY (PersonID) REFERENCES People (PersonID);


CREATE TABLE Authors (
    AuthorID    INT            IDENTITY (1, 1) PRIMARY KEY,
    PersonID    INT            NOT NULL,
    Nationality VARCHAR (50)  ,
    Biography   NVARCHAR (MAX)
);

ALTER TABLE Authors
    ADD CONSTRAINT uq_authors_person UNIQUE (PersonID);

ALTER TABLE Authors
    ADD CONSTRAINT fk_authors_person FOREIGN KEY (PersonID) REFERENCES People (PersonID);


CREATE TABLE Memberships (
    MembershipID   INT          IDENTITY (1, 1) PRIMARY KEY,
    MemberID       INT          NOT NULL,
    CreatedBy      INT          NOT NULL,
    MembershipType VARCHAR (50) NOT NULL,
    Status         VARCHAR (30) NOT NULL,
    CreatedDate    DATE         NOT NULL,
    ExpiryDate     DATE         NOT NULL
);

ALTER TABLE Memberships
    ADD CONSTRAINT uq_memberships_member UNIQUE (MemberID);

ALTER TABLE Memberships
    ADD CONSTRAINT fk_memberships_member FOREIGN KEY (MemberID) REFERENCES Members (MemberID);

ALTER TABLE Memberships
    ADD CONSTRAINT fk_memberships_emp FOREIGN KEY (CreatedBy) REFERENCES Employees (EmployeeID);


CREATE TABLE Genres (
    GenreID     INT            IDENTITY (1, 1) PRIMARY KEY,
    GenreName   VARCHAR (50)   NOT NULL,
    Description NVARCHAR (MAX)
);


CREATE TABLE Books (
    BookID          INT           IDENTITY (1, 1) PRIMARY KEY,
    GenreID         INT           NOT NULL,
    ISBN            VARCHAR (20)  NOT NULL,
    Title           VARCHAR (150) NOT NULL,
    Publisher       VARCHAR (100),
    PublicationYear INT          ,
    Quantity        INT           NOT NULL
);

ALTER TABLE Books
    ADD CONSTRAINT uq_books_isbn UNIQUE (ISBN);

ALTER TABLE Books
    ADD CONSTRAINT fk_books_genre FOREIGN KEY (GenreID) REFERENCES Genres (GenreID);


CREATE TABLE BookAuthors (
    BookAuthorID INT IDENTITY (1, 1) PRIMARY KEY,
    BookID       INT NOT NULL,
    AuthorID     INT NOT NULL
);

ALTER TABLE BookAuthors
    ADD CONSTRAINT uq_bookauthors_book_author UNIQUE (BookID, AuthorID);

ALTER TABLE BookAuthors
    ADD CONSTRAINT fk_bookauthors_book FOREIGN KEY (BookID) REFERENCES Books (BookID);

ALTER TABLE BookAuthors
    ADD CONSTRAINT fk_bookauthors_author FOREIGN KEY (AuthorID) REFERENCES Authors (AuthorID);


CREATE TABLE Loans (
    LoanID     INT             IDENTITY (1, 1) PRIMARY KEY,
    MemberID   INT             NOT NULL,
    BookID     INT             NOT NULL,
    IssuedBy   INT             NOT NULL,
    LoanDate   DATE            NOT NULL,
    DueDate    DATE            NOT NULL,
    ReturnDate DATE           ,
    FineAmount DECIMAL (10, 2)
);

ALTER TABLE Loans
    ADD CONSTRAINT fk_loans_member FOREIGN KEY (MemberID) REFERENCES Members (MemberID);

ALTER TABLE Loans
    ADD CONSTRAINT fk_loans_book FOREIGN KEY (BookID) REFERENCES Books (BookID);

ALTER TABLE Loans
    ADD CONSTRAINT fk_loans_emp FOREIGN KEY (IssuedBy) REFERENCES Employees (EmployeeID);


CREATE INDEX idx_books_title
    ON Books(Title);

CREATE INDEX idx_books_genre
    ON Books(GenreID);

CREATE INDEX idx_loans_member
    ON Loans(MemberID);

CREATE INDEX idx_loans_book
    ON Loans(BookID);
