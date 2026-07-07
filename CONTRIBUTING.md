# Contributing to NeuraGraph

We appreciate your interest in contributing to NeuraGraph! This document provides guidelines for contributions.

## Code of Conduct

- Be respectful and inclusive
- Provide constructive feedback
- Focus on the code, not the person
- Help others succeed

## Getting Started

1. Fork the repository
2. Clone your fork: `git clone https://github.com/your-username/neura-graph.git`
3. Create a feature branch: `git checkout -b feature/your-feature`
4. Install dependencies: `npm install`
5. Start development: `npm run dev`

## Development Guidelines

### Code Style
- Use TypeScript for type safety
- Follow ESLint rules (run `npm run lint`)
- Format code with Prettier (run `npm run format`)
- Write clear, descriptive variable names

### Commit Messages
Use conventional commits:
```
feat: add memory search feature
fix: resolve sync conflict issue
docs: update API documentation
test: add unit tests for encryption
refactor: improve performance
chore: update dependencies
```

### Pull Request Process

1. Update documentation
2. Add tests for new features
3. Run `npm run test` to verify
4. Update `CHANGELOG.md`
5. Create PR with clear description
6. Address review comments

### Testing

```bash
# Run all tests
npm run test

# Run specific test
npm run test -- memory.test.ts

# Coverage report
npm run test -- --coverage
```

## Architecture

- Follow the monorepo structure in `apps/` and `packages/`
- Reuse components from shared packages
- Keep features modular
- Document complex logic

## Performance

- Monitor bundle size: `npm run build`
- Test on slow networks (DevTools)
- Profile with browser DevTools
- Optimize images and assets

## Documentation

- Update README.md for user-facing changes
- Add JSDoc comments for functions
- Update API.md for endpoint changes
- Include examples in documentation

## Reporting Issues

Include:
- Clear title and description
- Steps to reproduce
- Expected vs actual behavior
- Browser/OS/version
- Screenshots if applicable

## Feature Requests

Describe:
- Problem you're solving
- Proposed solution
- Alternative approaches
- Impact and benefits

## Security

- Never commit secrets or keys
- Report security issues privately (security@neurograph.io)
- Review security.md for guidelines
- Use HTTPS/WSS in production

## License

By contributing, you agree your work is licensed under MIT (same as NeuraGraph).

Thank you for contributing! 🎉
