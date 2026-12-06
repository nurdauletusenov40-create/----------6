# Functional Test Report

Test environment: Windows, .NET 10 Release build, SQLite, ASP.NET Core MVC.

| Test ID | Scenario | Preconditions | Test steps | Expected result | Actual result | Status | Notes |
|---|---|---|---|---|---|---|---|
| T01 | Valid user registration | Registration page available | Open Register, enter valid name, email, password, confirmation, submit | New Student account is created and signed in | Automated model validation passed; full browser registration was not executed | MANUAL | Complete browser and database verification |
| T02 | Incorrect-password login | Valid account exists | Open Login and submit wrong password | Login is rejected | Incorrect-password UI flow was not executed | MANUAL | Verify lockout and error message in browser |
| T03 | Student accesses Admin functionality | Anonymous or Student account | Request `/Students/Create` | Access denied or login redirect | Anonymous `/Students` returned HTTP 302 to `/Account/Login` | PASS | Automated integration test |
| T04 | Create and edit student record | Authorized Admin account | Create a student, open Edit, change fields, save | Changes persist in SQLite | Create/edit code uses EF Core save operations; browser test not executed | MANUAL | Verify in SQLite after browser action |
| T05 | Search by name and specialization | Student records exist | Search by first/last name and specialty | Matching records displayed | EF query test created seven records and correctly matched three specialty records | PASS | Automated database test |
| T06 | Pagination while searching | More than five matching records | Search, navigate Next/Previous | Search parameter remains in links | Pagination implementation preserves `searchString`; browser navigation not executed | MANUAL | Manual UI verification |
| T07 | Valid JPEG/PNG upload | Admin account and valid image | Create/Edit student and upload JPEG or PNG | Image saved and displayed through profile-image action | Upload implementation inspected; browser upload not executed | MANUAL | Test PNG and JPEG in browser |
| T08 | Unauthorized file upload | Admin account and `.txt` or mismatched file | Upload unsupported file | File is rejected | Upload validator rejects extension/MIME/signature; browser test not executed | MANUAL | Use server-side validation in UI |
| T09 | Production error handling | Published app in Production | Request missing route/action | No stack trace or internal path | Automated Production test passed content checks for stack trace and connection text | PASS | Automated test |
| T10 | Release clean-environment run | Publish output and migrated SQLite database | Restore/build/publish, start publish output in Production | Main page and database operate | Release publish completed; published `/` returned HTTP 200 with migrated SQLite database | PASS | IIS not available |
| T11 | Required-field invalid input | Registration form available | Submit blank required fields | Validation errors displayed | Automated `DataAnnotations` validation found required-field errors | PASS | Automated test |
| T12 | CRUD deletion and unauthorized access | Admin and Student accounts exist | Student requests Delete; Admin deletes a record | Unauthorized denied; Admin permitted operation | Identity roles/tables test passed; browser deletion/authorization not executed | MANUAL | Use browser and database verification |
