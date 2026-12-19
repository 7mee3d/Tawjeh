USE LibraryDB;
GO

-- 01 - Display all employees with a salary greater than or equal to 1000,
-- ordered from highest to lowest salary
SELECT *
FROM Employees
WHERE Salary >= 1000
ORDER BY Salary DESC;


-- 02 - Display all books published after the year 2000,
-- ordered alphabetically by Title
SELECT *
FROM Books
WHERE PublicationYear > 2000
ORDER BY Title ASC;


-- 03 - Display all loans that have a fine (FineAmount > 0),
-- showing LoanID, MemberID, and FineAmount
SELECT LoanID, MemberID, FineAmount
FROM Loans
WHERE FineAmount > 0;


-- 04 - Insert a new book into the Books table (linked to an existing genre),
-- then link it to an existing author in the BookAuthors table
INSERT INTO Books (GenreID, ISBN, Title, Publisher, PublicationYear, Quantity)
VALUES (1, '978-0201633610', 'Design Patterns', 'Addison-Wesley', 1994, 4);

INSERT INTO BookAuthors (BookID, AuthorID)
VALUES (SCOPE_IDENTITY(), 1);


-- 05 - Increase the salary of all employees whose JobTitle is 'Librarian' by 10%
UPDATE Employees
SET Salary = Salary * 1.10
WHERE JobTitle = 'Librarian';


-- 06 - Delete any loan that has already been returned (ReturnDate IS NOT NULL)
-- and has a FineAmount of 0
DELETE FROM Loans
WHERE ReturnDate IS NOT NULL AND FineAmount = 0;


-- 07 - Display each member's name (FirstName, LastName)
-- along with their MembershipType, Status, and ExpiryDate
SELECT 
    p.FirstName,
    p.LastName,
    ms.MembershipType,
    ms.Status,
    ms.ExpiryDate
FROM Members m
INNER JOIN People p ON m.PersonID = p.PersonID
INNER JOIN Memberships ms ON m.MemberID = ms.MemberID;


-- 08 - Display all genres (GenreName) along with their book titles,
-- including genres that have no books yet
SELECT 
    g.GenreName,
    b.Title
FROM Genres g
LEFT JOIN Books b ON g.GenreID = b.GenreID;


-- 09 - Display all authors (full name and nationality)
-- along with the titles of the books they wrote
SELECT 
    p.FirstName + ' ' + p.LastName AS AuthorName,
    a.Nationality,
    b.Title
FROM Authors a
INNER JOIN People p ON a.PersonID = p.PersonID
LEFT JOIN BookAuthors ba ON a.AuthorID = ba.AuthorID
LEFT JOIN Books b ON ba.BookID = b.BookID;


-- 10 - Display all overdue loans (where ReturnDate > DueDate)
-- along with the borrowing member's name and the book title
SELECT 
    l.LoanID,
    p.FirstName + ' ' + p.LastName AS MemberName,
    b.Title AS BookTitle,
    l.DueDate,
    l.ReturnDate
FROM Loans l
INNER JOIN Members m ON l.MemberID = m.MemberID
INNER JOIN People p ON m.PersonID = p.PersonID
INNER JOIN Books b ON l.BookID = b.BookID
WHERE l.ReturnDate > l.DueDate;


-- 11 - Calculate the total salary (SUM(Salary)) and number of employees (COUNT)
-- for each JobTitle
SELECT 
    JobTitle,
    COUNT(EmployeeID) AS EmployeeCount,
    SUM(Salary) AS TotalSalary
FROM Employees
GROUP BY JobTitle;


-- 12 - Display each employee (IssuedBy) and the total number of loans
-- they have issued (COUNT(LoanID))
SELECT 
    e.EmployeeID,
    p.FirstName + ' ' + p.LastName AS EmployeeName,
    COUNT(l.LoanID) AS TotalLoansIssued
FROM Employees e
INNER JOIN People p ON e.PersonID = p.PersonID
LEFT JOIN Loans l ON e.EmployeeID = l.IssuedBy
GROUP BY e.EmployeeID, p.FirstName, p.LastName;


-- 13 - Calculate the total fines (SUM(FineAmount)) paid by each member,
-- and display only members whose total fines are greater than 0
SELECT 
    m.MemberID,
    p.FirstName + ' ' + p.LastName AS MemberName,
    SUM(l.FineAmount) AS TotalFines
FROM Members m
INNER JOIN People p ON m.PersonID = p.PersonID
INNER JOIN Loans l ON m.MemberID = l.MemberID
GROUP BY m.MemberID, p.FirstName, p.LastName
HAVING SUM(l.FineAmount) > 0;
