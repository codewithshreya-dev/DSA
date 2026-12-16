# Daily Lecture Plan: DSA + .NET Interview Prep

Every daily lecture has three parts:

| Part | What | Time |
|---|---|---|
| **A. DSA** | One data-structures/algorithms topic, coded in C# in `Program.cs` | ~50% |
| **B. Interview topic** | One topic from the interview checklist: concepts, likely questions, model answers | ~40% |
| **C. Story of the day** | Rehearse one resume bullet aloud: *what you did → why → challenge → trade-off → result* | ~10% |

**Homework each day:** 1 set of coding tasks + 3 interview questions, answered aloud (or in writing), then review them the next day.

Order follows the priority: **C# / ASP.NET Core → SQL → EF Core → React/JS → design.**

> **AI is not covered in these lectures for now.** You are learning AI (LLMs, RAG, agents, LangGraph) from tutorials on your own. Lectures 21–25 are revision lectures instead of AI deep dives.

---

## Schedule

| # | A. DSA | B. Interview topic | C. Story of the day |
|---|---|---|---|
| 1 | ✅ Variables, `if`, `%` | — | — |
| 2 | ✅ Loops, arrays, linear search, O(n) | — | — |
| 3 | ✅ Methods, strings, palindrome | **OOP:** classes, abstract class vs interface, polymorphism | Tell me about yourself (60–90 s) |
| 4 | Nested loops, 2D arrays, O(n²) | **SOLID** with real examples from your ERP | ERP overview: modules and your role |
| 5 | Binary search, O(log n) | **Value vs reference types**, `struct` vs `class` vs `record`, boxing | Sales Territory Rights: how it's implemented |
| 6 | Sorting I: bubble, selection, insertion | **Generics, delegates, `Func`/`Action`, events, extension methods, nullable refs** | Why are you leaving? |
| 7 | Hashing: `Dictionary`, `HashSet` problems | **Collections:** how `Dictionary` hashing works, `List` vs `HashSet` | Excel export with ClosedXML: large data and memory |
| 8 | Two pointers | **Exceptions** (patterns, custom), **memory:** GC generations, `IDisposable`, `using` | Biggest challenge |
| 9 | Sliding window | **async/await:** `Task`, deadlocks, `ConfigureAwait`, `async void` | Payment integration at Babynama: failures and retries |
| 10 | Prefix sums | **`IEnumerable` vs `IQueryable` vs `IAsyncEnumerable`**, LINQ deferred execution, `Select` vs `SelectMany`, `GroupBy`, joins | A mistake in production |
| 11 | Recursion basics | **ASP.NET Core pipeline**, middleware order, custom middleware | Socket.io real-time status at C-DAC |
| 12 | Recursion: backtracking intro | **DI:** Singleton / Scoped / Transient, Scoped-in-Singleton bug | A conflict you handled |
| 13 | Merge sort | **MVC vs Web API vs Minimal APIs**, model binding, validation, filters | — |
| 14 | Quick sort, sorting complexity summary | **Auth:** cookie vs JWT, claims, policies, `[Authorize(Policy=...)]` | How your 16 permission areas are enforced |
| 15 | Stack | **Config, Options pattern, logging, global error handling; REST:** status codes, idempotency, versioning, pagination | — |
| 16 | Queue, deque | **SQL I:** joins, `GROUP BY` / `HAVING`, subqueries | — |
| 17 | Monotonic stack problems | **SQL II:** window functions (`ROW_NUMBER`, `RANK`, running totals), CTEs. Practice: 2nd highest salary, top-N per group, duplicates | — |
| 18 | Linked list I | **Indexes:** clustered vs non-clustered, covering, `INCLUDE`, when an index hurts, execution plans | Which report was slow, what you indexed, how much faster |
| 19 | Linked list II: reverse, cycle, merge | **Transactions:** ACID, isolation levels, deadlocks, normalization; SPs vs functions vs views | — |
| 20 | Binary trees: traversals | **EF Core:** change tracking, `AsNoTracking`, N+1, `Include`, lazy vs eager, migrations, raw SQL, transactions | — |
| 21 | Binary search tree | **Revision 1:** C# core (OOP, SOLID, types, generics, collections, exceptions, async) | Draw your chatbot on paper |
| 22 | Tree problems: height, LCA, level order | **Revision 2:** ASP.NET Core (pipeline, DI, APIs, auth, config, REST) | — |
| 23 | Heap / priority queue | **Revision 3:** SQL (joins, window functions, indexes, transactions) | — |
| 24 | Graphs: representation, BFS | **Revision 4:** EF Core + LINQ | — |
| 25 | Graphs: DFS, connected components | **Revision 5:** rapid-fire mixed .NET + SQL questions | PharmaOps project walkthrough |
| 26 | Topological sort | **JavaScript:** closures, event loop, promises, `this`, `let`/`const`/`var`, hoisting, debounce | — |
| 27 | Dynamic programming I: memoization | **React:** hooks, Context vs Redux, re-renders, keys; **Next.js:** SSR vs SSG vs CSR, App Router | — |
| 28 | DP II: tabulation, classic problems | **Web:** Socket.io vs polling vs SSE, protected routes, JWT storage, CORS, cookies vs sessions, OWASP (SQLi, XSS, CSRF) | — |
| 29 | Greedy | **Design patterns:** Repository, Unit of Work, Factory, Strategy, Singleton; Clean / N-tier architecture | — |
| 30 | Tries | **LLD:** design the Purchase Order module (entities, relationships, APIs); caching (`IMemoryCache`, Redis), background jobs, rate limiting | — |
| 31 | Mixed revision problems | **System design:** URL shortener, notification system | — |
| 32 | Mock coding round | **Basics:** Git (rebase vs merge, conflicts), Linux, HTTP/HTTPS, Docker | Full behavioral mock interview |

---

## Before interviews (checklist)
- [ ] PharmaOps (10/2026 – Present): make the GitHub repo public and add a good README
- [ ] LangChain, C++, Linux on the resume: brush up or remove them
- [ ] Have numbers ready for every resume bullet (speed-ups, users, data size)
