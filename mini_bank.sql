-- ============================================
-- FINAL CLEAN SQL  
-- ============================================

DROP DATABASE IF EXISTS mini_bank;
CREATE DATABASE mini_bank;
USE mini_bank;

-- TABLE 1: Users (with password)
CREATE TABLE users (
    user_id  INT AUTO_INCREMENT PRIMARY KEY,
    name     VARCHAR(100),
    password VARCHAR(100)
);

-- TABLE 2: Accounts
CREATE TABLE accounts (
    account_id INT AUTO_INCREMENT PRIMARY KEY,
    user_id    INT UNIQUE,
    balance    DECIMAL(10,2),
    FOREIGN KEY (user_id) REFERENCES users(user_id)
);

-- TABLE 3: Loans
CREATE TABLE loans (
    loan_id    INT AUTO_INCREMENT PRIMARY KEY,
    account_id INT,
    amount     DECIMAL(10,2),
    status     VARCHAR(20),
    FOREIGN KEY (account_id) REFERENCES accounts(account_id)
);

-- TABLE 4: Transactions (THIS WAS MISSING)
CREATE TABLE transactions (
    txn_id     INT AUTO_INCREMENT PRIMARY KEY,
    account_id INT NOT NULL,
    amount     DECIMAL(10,2) NOT NULL,
    type       VARCHAR(10) NOT NULL,
    txn_date   DATETIME DEFAULT NOW(),
    FOREIGN KEY (account_id) REFERENCES accounts(account_id)
);

-- ============================================
-- INSERT DATA
-- ============================================
INSERT INTO users (name, password) VALUES
('Jiya',  'jiya123'),
('Rahul', 'rahul123'),
('Miya',  'miya123'),
('David', 'david123'),
('Eva',   'eva123');

INSERT INTO accounts (user_id, balance) VALUES
(1, 5000),
(2, 3200),
(3, 4500),
(4, 6000),
(5, 2800);

INSERT INTO loans (account_id, amount, status) VALUES
(1, 10000, 'active'),
(3,  5000, 'active'),
(4,  7000, 'paid');

-- ============================================
-- VERIFY: Should show 4 tables
-- ============================================
SHOW TABLES;
SELECT * FROM users;
SELECT * FROM accounts;
SELECT * FROM loans;
SELECT * FROM transactions;