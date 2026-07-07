# Security Policy

## Reporting Security Issues

**Please do not open public issues for security vulnerabilities.**

Instead, email: security@neurograph.io

Include:
- Description of vulnerability
- Steps to reproduce
- Potential impact
- Your contact information

We'll respond within 24 hours and work with you on a fix.

## Security Features

### Authentication
- JWT tokens with 1-hour expiration
- Refresh tokens with 30-day expiration
- Optional multi-factor authentication
- Secure password hashing (bcrypt)

### Encryption
- End-to-end encryption for all data
- TweetNaCl (Curve25519)
- ChaCha20-Poly1305 for symmetric encryption
- BLAKE2b for hashing

### Network
- HTTPS/TLS 1.3 only
- CORS restrictions
- CSRF protection
- Rate limiting

### Database
- Parameterized queries to prevent SQL injection
- Row-level security in PostgreSQL
- Encrypted fields for sensitive data
- Audit logging

## Security Best Practices

### For Users
1. Use strong, unique passwords
2. Enable multi-factor authentication
3. Keep software updated
4. Don't share access tokens
5. Review account activity regularly

### For Developers
1. Never commit secrets
2. Use environment variables for config
3. Validate all user inputs
4. Follow OWASP guidelines
5. Regular dependency updates
6. Code review before merge

### For Deployments
1. Use HTTPS with valid certificates
2. Enable CORS appropriately
3. Set secure headers
4. Use strong database passwords
5. Regular backups
6. Monitor for suspicious activity

## Vulnerability Disclosure

We follow responsible disclosure:
1. Private report to maintainers
2. 90-day timeline to patch
3. Public disclosure after patch
4. Security advisory published

## Compliance

- GDPR compliant
- CCPA compliant
- SOC 2 ready
- Privacy-first approach

## Updates

Security patches are released as soon as possible. Users are notified via:
- GitHub Security Advisories
- Email to users (when available)
- Release notes with "Security" label

## Acknowledgments

We thank security researchers who help keep NeuraGraph secure.
Researchers will be acknowledged (if desired) in:
- Security advisory
- Acknowledgments page
- Release notes

---

Last updated: 2024
