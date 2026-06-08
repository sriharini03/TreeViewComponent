CREATE DATABASE TreeViewDb;
GO
 
USE TreeViewDb;
GO
 
INSERT INTO TreeNodes (ParentId, Label) VALUES
(NULL, 'Company'),
(1,    'Engineering'),
(1,    'Finance'),
(1,    'Marketing'),
(2,    'Dev Team'),
(2,    'QA Team'),
(5,    'John Smith'),
(5,    'Sarah Jones'),
(5,    'Mike Brown'),
(6,    'Lisa White'),
(6,    'Tom Clark');

SELECT * FROM TreeNodes;

ALTER TABLE TreeNodes
DROP COLUMN Type;
