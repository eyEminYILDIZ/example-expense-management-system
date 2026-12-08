Select * FROM "Tenants";

Select * FROM "Users";

SELECT * FROM "Roles";

SELECT * FROM "RoleBindings";

SELECT * FROM "DomainEvents";

select * from "ExpenseRoots";

select *
from "ExpenseRoots"
WHERE
    "Id" = '01a25011-d64b-7579-a4e6-6ec94efdb180';

select *
from "ExpenseApprovals"
WHERE
    "ExpenseRootId" = '01a255a5-d7cc-7779-8ee3-78d000a21140'
ORDER BY "Index";