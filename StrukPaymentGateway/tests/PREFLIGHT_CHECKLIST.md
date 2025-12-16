# Pre-Flight Checklist

## Build & Deployment

- [ ] Solution builds without errors: `dotnet build`
- [ ] No compiler warnings
- [ ] All NuGet packages restored
- [ ] Migrations applied successfully
- [ ] Database file created (payment_gateway.db)

## API Endpoints

- [ ] GET /health returns "healthy"
- [ ] GET / returns API info
- [ ] GET /swagger loads Swagger UI
- [ ] POST /api/payments creates payment
- [ ] GET /api/payments/{id} returns payment
- [ ] GET /api/payments returns paginated list

## Admin Panel

- [ ] http://localhost:7223/Admin loads dashboard
- [ ] Dashboard shows correct statistics
- [ ] /Admin/Transactions shows transactions list
- [ ] /Admin/Transactions/{id} shows transaction details
- [ ] Pagination works
- [ ] Filtering works
- [ ] Responsive design on mobile/tablet

## Test Cards

- [ ] 4242424242424242 succeeds
- [ ] 4000000000000002 fails (declined)
- [ ] 4000000000000019 fails (insufficient funds)
- [ ] Amounts >= $5000 fail
- [ ] Amounts < $1000 succeed

## Webhooks

- [ ] Webhook configuration in appsettings.json
- [ ] payment.created event sent
- [ ] payment.succeeded event sent
- [ ] payment.failed event sent
- [ ] Webhook deliveries saved to database

## Logging

- [ ] Console logging works
- [ ] File logging works (logs/ directory)
- [ ] Log entries contain transaction IDs
- [ ] Errors are logged with stack traces

## Documentation

- [ ] README.md is complete and accurate
- [ ] API endpoints documented
- [ ] Test cards listed
- [ ] Installation instructions clear
- [ ] Test scenarios documented

## Code Quality

- [ ] No hardcoded secrets
- [ ] XML documentation on public methods
- [ ] Consistent naming conventions
- [ ] Proper error handling throughout
- [ ] Async/await used correctly

## Security

- [ ] No sensitive data in logs (full card numbers)
- [ ] Card numbers masked in responses (••••4242)
- [ ] CORS configured
- [ ] Input validation on all endpoints

## Performance

- [ ] Payment creation < 2s
- [ ] API responses < 500ms
- [ ] Admin panel loads < 2s
- [ ] Database queries optimized

## Edge Cases

- [ ] Empty database handled gracefully
- [ ] Invalid transaction IDs return 404
- [ ] Malformed JSON returns 400
- [ ] Validation errors return detailed messages
