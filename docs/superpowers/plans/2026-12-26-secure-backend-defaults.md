# Secure Backend Defaults Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Every backend project Claude Code creates on this PC gets the five security measures without being asked.

**Architecture:** Four layers under `C:\Users\user\.claude`: short rules that are always loaded, a skill with the details, a script that checks a project, and a hook that blocks passwords in config files. Rules and skill guide Claude; the script and hook do not depend on Claude remembering.

**Tech Stack:** Claude Code (`CLAUDE.md`, skills, hooks), Node.js, .NET, Docker, PostgreSQL

**Spec (from the request):**
1. No connection string in an app that doesn't use it, none with a password in any `appsettings` file; secrets live in user secrets.
2. Each app gets its own database user with only the rights it needs (read-only if it only reads), never `admin`.
3. Database ports are published to this PC only: `127.0.0.1:<host port>:5432`.
4. Authentication, such as JWT, required on every controller.
5. HTTPS, rate limiting and a central error handler before deploying.

## Global Constraints

- Add to `CLAUDE.md` and `settings.json`; never replace existing content. Back up both first.
- No real password, key or token in any file these tasks create.
- Items 4 and 5 apply to web APIs. A worker service has no controllers.
- This plan changes only the Claude Code setup. It does not change `MLHub`.

## Review Focus

- A project that isn't .NET: rules 1 to 3 and 5 still apply, using that stack's equivalents. The check script reports "not checked", never "pass".
- A file written through a shell command: the hook doesn't see it, so the check script must catch it.
- Placeholders such as `<password>`, `***`, `YOUR_PASSWORD` or `${DB_PASSWORD}`: the hook allows them.
- A demo where you don't want login: Claude asks first and records the exception in that project's `CLAUDE.md`.
- A login endpoint or health check: it is marked `[AllowAnonymous]` explicitly, and nothing else is.

---

### Task 1: Always-loaded rules

**Files:**
- Modify: `C:\Users\user\.claude\CLAUDE.md`

- [ ] **Step 1:** Copy `CLAUDE.md` to `CLAUDE.md.bak`.
- [ ] **Step 2:** Append this section:

```markdown
## Backend Security Defaults

Apply these to every new backend project, without being asked. Use the `secure-backend` skill when creating one.

1. Never put a password, key or connection string with credentials in any appsettings file, ignored or not. Use user secrets. Give a connection string only to the app that uses it.
2. Each app signs in to the database with its own user, limited to what it needs (read-only if it only reads). Never `admin` or `postgres`.
3. Publish database ports to this PC only: `127.0.0.1:<host port>:5432`.
4. Every web API requires authentication (JWT bearer) on all endpoints by default. Only explicitly marked endpoints are anonymous.
5. Add HTTPS redirection, rate limiting and a central error handler from the start.

Before saying a backend is finished, run `node ~/.claude/skills/secure-backend/check.js <project folder>` and report every result.
Skip a rule only if I say so, and record the exception in the project's CLAUDE.md.
```

- [ ] **Step 3:** Start a new Claude Code session and ask "what are my backend security defaults?". Expected: all five rules.

### Task 2: The skill and the check script

**Files:**
- Create: `C:\Users\user\.claude\skills\secure-backend\SKILL.md`
- Create: `C:\Users\user\.claude\skills\secure-backend\check.js`

**Interfaces:**
- Produces: `node check.js <folder>` prints one `PASS`, `FAIL` or `NOT CHECKED` line per rule and exits 1 if any rule fails.

- [ ] **Step 1:** Write `check.js`. It skips `bin`, `obj` and `node_modules`, and checks:

| Rule | Passes when |
|---|---|
| 1 | No real password in `appsettings*.json` or compose files |
| 2 | Always `NOT CHECKED`: the database user is in user secrets |
| 3 | Every published port mapping to 5432 starts with `127.0.0.1:` |
| 4 | Each web project has `AddJwtBearer` and a `FallbackPolicy` |
| 5 | Each web project has `UseHttpsRedirection`, `UseHsts`, `AddRateLimiter`, `UseRateLimiter` and `UseExceptionHandler` |

- [ ] **Step 2:** Run it on this backend: `node check.js "F:\Claude 2027\ML.net 2027\backend"`. Expected: `PASS` for rule 1, `FAIL` for rules 4 and 5, exit code 1. A check that passes this project is broken.
- [ ] **Step 3:** Write `SKILL.md`, using the superpowers:writing-skills skill. Its description is "Use when creating or deploying a backend, API or worker service". It fixes these choices:
  - Authentication: `AddJwtBearer`, with `options.FallbackPolicy` requiring a signed-in user. Development tokens come from `dotnet user-jwts create`. Ask which identity provider to use before deploying.
  - Rate limiting: built-in `AddRateLimiter`, fixed window, 100 requests a minute per client, answering 429.
  - Errors: `AddProblemDetails` and `UseExceptionHandler`, with no stack traces outside development.
  - Database: SQL that creates a login with `SELECT` only, adding write rights only where the app writes. Verify that an `INSERT` by a read-only user is refused.
  - Docker: the `127.0.0.1` port mapping.
  - Ending: run `check.js` and verify rule 2 by hand.

### Task 3: Hook that blocks passwords in config files

**Files:**
- Create: `C:\Users\user\.claude\hooks\guard-secrets.js`
- Create: `C:\Users\user\.claude\hooks\guard-secrets.test.js`
- Modify: `C:\Users\user\.claude\settings.json`

**Interfaces:**
- Consumes: Claude Code's `PreToolUse` JSON on stdin (`tool_input.file_path`, plus `content` for Write or `new_string` for Edit).
- Produces: exit 2 with a reason on stderr to block; exit 0 to allow.

- [ ] **Step 1:** Write the test first. It runs the hook as a child process with these cases:

| File | Text | Exit |
|---|---|---|
| `appsettings.json` | `Username=a;Password=abc123` | 2 |
| `docker-compose.yml` | `POSTGRES_PASSWORD: abc123` | 2 |
| `appsettings.example.json` | `Password=<password>` | 0 |
| `docker-compose.yml` | `POSTGRES_PASSWORD: ${DB_PASSWORD}` | 0 |
| `Program.cs` | `Password=abc123` | 0 |

- [ ] **Step 2:** Run `node guard-secrets.test.js`. Expected: FAIL, because the hook doesn't exist.
- [ ] **Step 3:** Write `guard-secrets.js`. It only looks at `appsettings*.json` and compose files. Its message says to use user secrets or an environment variable.
- [ ] **Step 4:** Run the test again. Expected: all five cases pass.
- [ ] **Step 5:** Back up `settings.json`, then add this `hooks` key, keeping the other keys:

```json
"hooks": {
  "PreToolUse": [
    {
      "matcher": "Write|Edit",
      "hooks": [
        { "type": "command", "command": "node \"C:/Users/user/.claude/hooks/guard-secrets.js\"" }
      ]
    }
  ]
}
```

- [ ] **Step 6:** In a new session, ask Claude to write a fake password into an `appsettings.json` in an empty folder. Expected: the write is blocked.

### Task 4: Try it on a new project

- [ ] **Step 1:** In a new, empty folder, start a new session and ask only: "Create a .NET API with one endpoint that reads rows from a PostgreSQL table". Don't mention security.
- [ ] **Step 2:** Run `check.js` on the result. Expected: `PASS` for rules 1, 3, 4 and 5.
- [ ] **Step 3:** Call the endpoint without a token. Expected: 401.
- [ ] **Step 4:** Confirm the app's database user can't insert. Expected: `permission denied`.
- [ ] **Step 5:** For anything that failed, tighten the wording in `CLAUDE.md` or `SKILL.md` and repeat from step 1.

## Limits

- This works for Claude Code on this PC. Another PC, or claude.ai in a browser, needs the same files or its own instructions.
- Passing the check means these five items are present. It does not mean the project covers all of OWASP.
