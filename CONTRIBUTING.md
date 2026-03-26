# Contributing to EfCore.AuditTrail

Thank you for your interest in contributing! We welcome bug reports, feature requests, and pull requests.

## Getting Started

1. **Fork the repository** on GitHub
2. **Clone your fork** locally: `git clone https://github.com/your-username/EfCore.AuditTrail.git`
3. **Create a feature branch**: `git checkout -b feature/my-feature`
4. **Make your changes** and ensure tests pass: `dotnet test`
5. **Commit** with clear messages: `git commit -am 'Add my feature'`
6. **Push** to your fork: `git push origin feature/my-feature`
7. **Create a Pull Request** to the main repository

## Code Quality

- All public APIs must have XML doc comments
- Enable nullable reference types (`<Nullable>enable</Nullable>`)
- Use implicit usings and file-scoped namespaces
- Write tests for new functionality (use xUnit)
- Follow C# naming conventions

## Testing

Run the test suite before submitting:

```bash
dotnet test
```

Tests are located in `tests/EfCore.AuditTrail.Tests/` using xUnit.

## Reporting Issues

Please provide:
- A clear description of the issue
- Steps to reproduce
- Expected vs. actual behavior
- Environment (.NET version, OS, database)
- Minimal code example if applicable

## Feature Requests

Describe the use case and why it's valuable. We prioritize features that:
- Maintain zero-configuration philosophy
- Work with all supported .NET versions and databases
- Have clear audit/compliance benefits
- Don't add external dependencies

## License

By contributing, you agree that your contributions will be licensed under the MIT License.
