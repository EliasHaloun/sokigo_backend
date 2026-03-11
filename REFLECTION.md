## 1. Did you use any AI tools? If so, which ones and how did they help?

* **Cursor AI Assistant** (integrated):
  * Summarized `AGENTS.md` and `TASK.md`.
  * Suggested basic code structure for:
    * DTOs
    * Commands
    * Handlers
    * Controllers
  * Helped identify compile errors quickly.

* **ChatGPT (external)**:
  * Enhanced understanding of **MediatR**.
  * Learned more about **Serilog**.
  * Deepened knowledge of the **CQRS pattern**.
  * Clarified concepts, architecture decisions, and best practices.
  * Assisted in generating and structuring `.md` documentation.

> **Note:** AI tools were mainly used for learning, guidance, and quick feedback during development.  
> All implementation, integration, and design decisions were made independently and aligned with the project requirements and architecture.

---

## 2. If you used AI: were there moments where it gave you something wrong or that didn't match our conventions?

Yes. At one point the AI suggested code that caused duplicate types because both the Part 1 and Part 2 versions of `CreateNoteCommand` and `CreateNoteCommandHandler` were in the same namespace. I noticed this through build errors and by comparing the structure with the rules in `AGENTS.md`. I fixed it by adjusting the `.csproj` exclusions and ensuring only the correct implementation was compiled.


## 3. What was the hardest part of the task and how did you approach it?

The hardest part was turning the guidelines in `AGENTS.md` (CQRS, MediatR handlers, Unit of Work, thin controllers) into a consistent implementation that worked with the Part 1 files.
I tackled this by reading the conventions, drafting code, and then reviewing and adjusting it until it fit the expected structure.

## 4. What would you improve or add given more time?

I would add stronger validation and tests for the Create Maintenance Note feature. 
For example, validating the `Status` field more strictly and adding unit tests for the command handler and controller to cover both success and failure scenarios.