USE LibraryDB;


GO
INSERT  INTO People (
    FirstName,
    LastName,
    DateOfBirth,
    Email,
    Phone,
    Address
)
VALUES              ('Ahmad', 'Ali', '1985-05-10', 'ahmad@lib.com', '0591111111', 'Gaza'),
                    ('Sara', 'Hassan', '1995-08-20', 'sara@lib.com', '0592222222', 'Ramallah'),
                    ('Omar', 'Khaled', '2000-01-15', 'omar@mail.com', '0593333333', 'Nablus'),
                    ('Lina', 'Sami', '1999-11-02', 'lina@mail.com', '0594444444', 'Hebron'),
                    ('Robert', 'Martin', '1952-12-05', 'robert@author.com', '0595555555', 'USA'),
                    ('Naguib', 'Mahfouz', '1911-12-11', 'naguib@author.com', '0596666666', 'Egypt');

INSERT  INTO Employees (
    PersonID,
    ManagerID,
    JobTitle,
    Salary,
    HireDate,
    LeaveDate
)
VALUES                 (1, NULL, 'Library Manager', 1500.00, '2020-01-01', NULL),
                       (2, 1, 'Librarian', 900.00, '2022-03-15', NULL);

INSERT  INTO Members (
    PersonID,
    JoinDate
)
VALUES               (3, '2024-01-10'),
                     (4, '2024-06-01');

INSERT  INTO Authors (
    PersonID,
    Nationality,
    Biography
)
VALUES               (5, 'American', 'Software engineer and author of Clean Code.'),
                     (6, 'Egyptian', 'Nobel Prize-winning Egyptian writer.');

INSERT  INTO Memberships (
    MemberID,
    CreatedBy,
    MembershipType,
    Status,
    CreatedDate,
    ExpiryDate
)
VALUES                   (1, 2, 'Gold', 'Active', '2024-01-10', '2025-01-10'),
                         (2, 2, 'Standard', 'Active', '2024-06-01', '2025-06-01');

INSERT  INTO Genres (
    GenreName,
    Description
)
VALUES              ('Programming', 'Software development and computer science books'),
                    ('Literature', 'Classic and modern novels');

INSERT  INTO Books (
    GenreID,
    ISBN,
    Title,
    Publisher,
    PublicationYear,
    Quantity
)
VALUES             (1, '978-0132350884', 'Clean Code', 'Prentice Hall', 2008, 5),
                   (1, '978-0134494166', 'Clean Architecture', 'Prentice Hall', 2017, 3),
                   (2, '978-0385264679', 'Palace Walk', 'Anchor Books', 1956, 2);

INSERT  INTO BookAuthors (
    BookID,
    AuthorID
)
VALUES                   (1, 1),
                         (2, 1),
                         (3, 2);

INSERT  INTO Loans (
    MemberID,
    BookID,
    IssuedBy,
    LoanDate,
    DueDate,
    ReturnDate,
    FineAmount
)
VALUES             (1, 1, 2, '2025-01-01', '2025-01-15', '2025-01-14', 0.00),
                   (1, 2, 2, '2025-02-01', '2025-02-15', '2025-02-20', 10.50),
                   (2, 3, 2, '2025-03-01', '2025-03-15', NULL, 0.00);