# Test Scenarios and Expected Results

## Payment Processing Test Cases

### TC001: Successful Payment (Test Card 4242)
**Test Card**: 4242424242424242  
**Amount**: $99.99  
**Expected**: Status = Succeeded  
**Webhook Events**: payment.created, payment.succeeded  

### TC002: Card Declined (Test Card 0002)
**Test Card**: 4000000000000002  
**Amount**: $50.00  
**Expected**: Status = Failed, decline_code = "card_declined"  
**Webhook Events**: payment.created, payment.failed  

### TC003: Insufficient Funds (Test Card 0019)
**Test Card**: 4000000000000019  
**Amount**: $25.00  
**Expected**: Status = Failed, decline_code = "insufficient_funds"  
**Webhook Events**: payment.created, payment.failed  

### TC004: High Amount Limit
**Test Card**: 4242424242424242  
**Amount**: $5,500.00  
**Expected**: Status = Failed, decline_code = "amount_too_high"  
**Webhook Events**: payment.created, payment.failed  

### TC005: Low Amount Success
**Test Card**: Any valid card  
**Amount**: $5.00  
**Expected**: Status = Succeeded  
**Webhook Events**: payment.created, payment.succeeded  

### TC006: Random Failure (10% rate)
**Test Card**: Any valid card  
**Amount**: $1,500.00  
**Expected**: ~10% chance of failure  
**Webhook Events**: payment.created, payment.succeeded OR payment.failed  

---

## Validation Test Cases

### TC101: Invalid Card Number
**Input**: cardNumber = "1234"  
**Expected**: 400 Bad Request, validation error  

### TC102: Missing Required Fields
**Input**: Missing customerId  
**Expected**: 400 Bad Request, validation error  

### TC103: Invalid Email Format
**Input**: customerEmail = "notanemail"  
**Expected**: 400 Bad Request, validation error  

### TC104: Amount Out of Range
**Input**: amount = -10.00  
**Expected**: 400 Bad Request, validation error  

### TC105: Invalid Card Expiration
**Input**: cardExpMonth = 13  
**Expected**: 400 Bad Request, validation error  

---

## API Endpoint Test Cases

### TC201: Get Payment by Valid ID
**Input**: GET /api/payments/{validId}  
**Expected**: 200 OK, transaction details  

### TC202: Get Payment by Invalid ID
**Input**: GET /api/payments/invalidId  
**Expected**: 404 Not Found  

### TC203: List Payments - No Filters
**Input**: GET /api/payments  
**Expected**: 200 OK, paginated list  

### TC204: List Payments - Filter by Status
**Input**: GET /api/payments?status=Succeeded  
**Expected**: 200 OK, only succeeded transactions  

### TC205: List Payments - Pagination
**Input**: GET /api/payments?page=2&pageSize=10  
**Expected**: 200 OK, page 2 results  

---

## Admin Panel Test Cases

### TC301: Dashboard Statistics
**Action**: Load /Admin  
**Expected**: Correct counts for total, succeeded, failed, volume  

### TC302: Recent Transactions Display
**Action**: Load /Admin  
**Expected**: Last 10 transactions in table  

### TC303: Transactions List Pagination
**Action**: Navigate pages in /Admin/Transactions  
**Expected**: Correct pagination, different results per page  

### TC304: Transaction Status Filter
**Action**: Filter by "Succeeded" in /Admin/Transactions  
**Expected**: Only succeeded transactions shown  

### TC305: Transaction Detail View
**Action**: Click transaction ID  
**Expected**: Full transaction details displayed  

---

## Webhook Test Cases

### TC401: Webhook Delivery on Success
**Setup**: Configure webhook.site URL  
**Action**: Create successful payment  
**Expected**: 3 webhooks received (created, succeeded)  

### TC402: Webhook Delivery on Failure
**Setup**: Configure webhook.site URL  
**Action**: Create failed payment  
**Expected**: 2 webhooks received (created, failed)  

### TC403: Webhook Disabled
**Setup**: Set Webhook:Enabled = false  
**Action**: Create payment  
**Expected**: No webhooks sent  

---

## Performance Test Cases

### TC501: API Response Time
**Test**: Create payment with 4242 card  
**Expected**: Response < 2 seconds  

### TC502: Database Query Performance
**Test**: Get all payments (100 transactions)  
**Expected**: Response < 500ms  

### TC503: Admin Dashboard Load Time
**Test**: Load dashboard with 100 transactions  
**Expected**: Page load < 2 seconds  

---

## Error Handling Test Cases

### TC601: Database Connection Error
**Scenario**: Delete payment_gateway.db while running  
**Expected**: Graceful error, error logged  

### TC602: Invalid JSON in Request
**Input**: Malformed JSON  
**Expected**: 400 Bad Request, error details  

### TC603: Webhook Endpoint Unreachable
**Setup**: Set webhook URL to invalid endpoint  
**Expected**: Error logged, payment still succeeds, webhook delivery saved with null status  
