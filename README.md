We will build a lightweight, visually stunning Task Management System in Blazor Server (.NET 9). It will allow users to manage employees, assign tasks with completion deadlines, track delays, and visualize stats on a beautiful dashboard.

Proposed System Features
Database Persistence: SQLite database using EF Core. Automatic creation and migration on startup using context.Database.EnsureCreated().


Dashboard:
Stat cards (Total, Completed, Pending, Delayed tasks).
"Delayed Tasks" list highlighting overdue items and their delay reasons.
Interactive charts/progress bars for employee workload and task status distributions.


Task Management:
Add, edit, delete tasks.
Assign to employees.
Define due dates (completion timelines).
Automatic delay detection (if current date > due date and not completed).
Ability to mark tasks as "Delayed" and input a Delay Reason and Expected Delay Duration.


Employee Management:
List employees.
Add/edit employees.
View detailed individual employee performance (tasks completed on time vs. delayed).


Modern Premium UI:
Sleek dark sidebar with glassmorphic cards and subtle gradient accents.
Micro-animations and smooth transitions.
Custom CSS to override basic templates and provide a premium experience.

make data base and run migration (update databse)
