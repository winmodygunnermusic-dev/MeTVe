# Contributing to MeTVe

Thanks for helping improve MeTVe.

## Project principles

- Preserve the classic ASP.NET Web Forms / .NET Framework 4.0 compatibility line unless a change is explicitly isolated behind a newer optional component.
- Keep the browser control panel usable without a JavaScript framework or WebSocket service.
- Never label simulated playout, streaming, analytics, billing, or SMS as production integrations.
- Keep secrets, credentials, private media, and generated runtime state out of Git.
- Prefer small changes with a reproducible test plan.

## Development workflow

1. Fork the repository and create a feature branch.
2. Describe the problem and intended behavior in the pull request.
3. Keep C# compatible with the repository's target compiler/runtime.
4. Validate XML, JSON, scripts, and source formatting.
5. Test affected workflows on a supported development environment; document any environment that was not available.
6. Update README.md and DEVELOPMENT_STATUS.md when behavior or limitations change.

## Pull request checklist

- [ ] No credentials, user data, or private media included.
- [ ] No unsupported modern framework added to the legacy web application.
- [ ] Errors are reported honestly; no fake success responses.
- [ ] New API parameters are validated.
- [ ] Tests or manual verification steps are documented.
- [ ] Simulation-only integrations are clearly identified.

## Reporting issues

Include the repository/commit, exact steps to reproduce, expected behavior, actual behavior, and relevant redacted logs. Never post passwords, access tokens, personal data, or private broadcast URLs.
