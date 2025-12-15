-- get the mariadb version
-- select version();

-- create database budget_analyst;

use budget_analyst;

-- create test userid and grant access 
/*
CREATE USER 'goofball'@'localhost' identified By '';
select user, host from mysql.user;
show grants for 'goofball'@'localhost';
grant all privileges on *.* to 'goofball'@'localhost';
flush privileges;
-- drop user 'goofball'@'%';
*/

drop table if exists Expenses;

CREATE TABLE Expenses (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Value decimal(10,2) NOT NULL,
    Description VARCHAR(100) DEFAULT '',
    DateCreated DATETIME DEFAULT NOW(),
    DateUpdated TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CreatedBy VARCHAR(50) NOT NULL DEFAULT '',
    UpdatedBy VARCHAR(50) NOT NULL DEFAULT ''
 );


select * from Expenses;

drop table if exists Deposits;

CREATE TABLE Deposits (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Value decimal(10,2) NOT NULL,
    Description VARCHAR(100) DEFAULT '',
    DateCreated DATETIME DEFAULT NOW(),
    DateUpdated TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CreatedBy VARCHAR(50) NOT NULL DEFAULT '',
    UpdatedBy VARCHAR(50) NOT NULL DEFAULT ''
 );

select * from Deposits;
