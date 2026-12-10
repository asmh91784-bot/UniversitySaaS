# UniversitySaaS - Multi-Tenant SaaS Application

## Description
University Management System as SaaS. Supports multiple universities (tenants), each tenant has its own users and students data, with full data isolation.

## Live Demo
http://universitysaas.somee.com/

## Source Code
https://github.com/asmh91784-bot/UniversitySaaS

## Technology
- ASP.NET MVC
- SQL Server
- Entity Framework

## Multi-Tenancy
- Each user belongs to a TenantId
- All queries filter by TenantId
- Tenant A cannot access Tenant B data, even by changing URL ID manually.
- Example: /Students/Edit/3 from another tenant shows "لا يمكن الوصول إلى بيانات مؤسسة أخرى"

## Test Accounts
- SuperAdmin: admin@admin.com / 123456
- Tenant A - University of Gadaref: Ibtism@gmail.com / 123456
- Tenant B - University of Khartoum: Ahmed@gmail.com / 123456

## Project Members
- عاصم حسن محمد
- الطيب خالد
- محمد عماد
- رباح حامد
- اسماء يوسف

## Lecturer
Abdallah Bilal Basheir Adam
University of Gedaref - Faculty of Computer Science and Information Technology
