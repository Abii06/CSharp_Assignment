
# Task 3 – IEnumerable vs IQueryable

## Objective
Understand the difference between `IEnumerable` and `IQueryable`, and learn why calling `ToList()` too early can affect performance.

## 1. IEnumerable

- Used to work with data available in application memory.
- Filtering is performed in C#.
- Commonly used with collections such as List and arrays.

Example:

```csharp
IEnumerable<Student> students = studentList;

var result = students.Where(s => s.Fee > 5000);
```

## 2. IQueryable

- Used to build queries that can be executed by a data provider.
- With Entity Framework Core, queries can be translated into SQL.
- Filtering can happen directly in the database.

Example:

```csharp
IQueryable<Student> students = db.Students;

var result = students.Where(s => s.Fee > 5000);
```

## 3. ToList() Performance Pitfall

Calling `ToList()` executes the query immediately and loads the results into memory.

Less efficient approach:

```csharp
var students = db.Students.ToList();

var result = students.Where(s => s.Fee > 5000);
```

Here, all students are loaded into memory before filtering.

Better approach:

```csharp
var result = db.Students
    .Where(s => s.Fee > 5000)
    .ToList();
```

Here, filtering happens in the database before the matching records are loaded into memory.

## 4. Difference Between IEnumerable and IQueryable

| IEnumerable | IQueryable |
|---|---|
| Works with in-memory data | Builds provider-based queries |
| Uses delegates for filtering | Uses expression trees |
| Filtering happens in application memory | A provider may translate filtering into SQL |
| Suitable for collections | Useful with databases and query providers |

## 5. Conclusion

`IEnumerable` is useful for working with data already in memory, while `IQueryable` is useful when querying data through providers such as Entity Framework Core.

Calling `ToList()` too early may load unnecessary records into memory. Applying filters before `ToList()` can reduce the amount of data retrieved from the database.
