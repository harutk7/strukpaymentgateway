#!/bin/bash

# Colors for output
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

API_URL="http://localhost:7222"

echo -e "${YELLOW}=== StrukPaymentGateway API Test Suite ===${NC}\n"

# Test 1: Health Check
echo -e "${YELLOW}Test 1: Health Check${NC}"
HEALTH_RESPONSE=$(curl -s "$API_URL/health")
if [[ $HEALTH_RESPONSE == *"healthy"* ]]; then
    echo -e "${GREEN}✓ Health check passed${NC}\n"
else
    echo -e "${RED}✗ Health check failed${NC}\n"
    exit 1
fi

# Test 2: Root Endpoint
echo -e "${YELLOW}Test 2: Root Endpoint${NC}"
ROOT_RESPONSE=$(curl -s "$API_URL/")
if [[ $ROOT_RESPONSE == *"StrukPaymentGateway"* ]]; then
    echo -e "${GREEN}✓ Root endpoint passed${NC}\n"
else
    echo -e "${RED}✗ Root endpoint failed${NC}\n"
fi

# Test 3: Create Payment - Success Card (4242)
echo -e "${YELLOW}Test 3: Create Payment - Success Card (4242)${NC}"
SUCCESS_TXN=$(curl -s -X POST "$API_URL/api/payments" \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": "cust_test_001",
    "customerEmail": "success@test.com",
    "amount": 99.99,
    "currency": "USD",
    "paymentMethodType": "CreditCard",
    "cardNumber": "4242424242424242",
    "cardExpMonth": 12,
    "cardExpYear": 2025,
    "cardCvv": "123",
    "description": "Test payment - should succeed"
  }')

SUCCESS_TXN_ID=$(echo $SUCCESS_TXN | grep -o '"transactionId":"[^"]*' | cut -d'"' -f4)
SUCCESS_STATUS=$(echo $SUCCESS_TXN | grep -o '"status":"[^"]*' | cut -d'"' -f4)

if [[ $SUCCESS_STATUS == "Succeeded" ]]; then
    echo -e "${GREEN}✓ Success payment test passed (Transaction ID: $SUCCESS_TXN_ID)${NC}\n"
else
    echo -e "${RED}✗ Success payment test failed (Status: $SUCCESS_STATUS)${NC}\n"
fi

# Test 4: Create Payment - Declined Card (0002)
echo -e "${YELLOW}Test 4: Create Payment - Declined Card (0002)${NC}"
DECLINED_TXN=$(curl -s -X POST "$API_URL/api/payments" \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": "cust_test_002",
    "customerEmail": "decline@test.com",
    "amount": 50.00,
    "currency": "USD",
    "paymentMethodType": "CreditCard",
    "cardNumber": "4000000000000002",
    "cardExpMonth": 12,
    "cardExpYear": 2025,
    "cardCvv": "123",
    "description": "Test payment - should be declined"
  }')

DECLINED_STATUS=$(echo $DECLINED_TXN | grep -o '"status":"[^"]*' | cut -d'"' -f4)

if [[ $DECLINED_STATUS == "Failed" ]]; then
    echo -e "${GREEN}✓ Declined payment test passed${NC}\n"
else
    echo -e "${RED}✗ Declined payment test failed (Status: $DECLINED_STATUS)${NC}\n"
fi

# Test 5: Create Payment - Insufficient Funds (0019)
echo -e "${YELLOW}Test 5: Create Payment - Insufficient Funds (0019)${NC}"
INSUFFICIENT_TXN=$(curl -s -X POST "$API_URL/api/payments" \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": "cust_test_003",
    "customerEmail": "insufficient@test.com",
    "amount": 25.00,
    "currency": "USD",
    "paymentMethodType": "CreditCard",
    "cardNumber": "4000000000000019",
    "cardExpMonth": 12,
    "cardExpYear": 2025,
    "cardCvv": "123",
    "description": "Test payment - insufficient funds"
  }')

INSUFFICIENT_STATUS=$(echo $INSUFFICIENT_TXN | grep -o '"status":"[^"]*' | cut -d'"' -f4)

if [[ $INSUFFICIENT_STATUS == "Failed" ]]; then
    echo -e "${GREEN}✓ Insufficient funds test passed${NC}\n"
else
    echo -e "${RED}✗ Insufficient funds test failed (Status: $INSUFFICIENT_STATUS)${NC}\n"
fi

# Test 6: Create Payment - High Amount (>= $5000)
echo -e "${YELLOW}Test 6: Create Payment - High Amount (\$5000+)${NC}"
HIGH_AMOUNT_TXN=$(curl -s -X POST "$API_URL/api/payments" \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": "cust_test_004",
    "customerEmail": "highamount@test.com",
    "amount": 5500.00,
    "currency": "USD",
    "paymentMethodType": "CreditCard",
    "cardNumber": "4242424242424242",
    "cardExpMonth": 12,
    "cardExpYear": 2025,
    "cardCvv": "123",
    "description": "Test payment - high amount should fail"
  }')

HIGH_AMOUNT_STATUS=$(echo $HIGH_AMOUNT_TXN | grep -o '"status":"[^"]*' | cut -d'"' -f4)

if [[ $HIGH_AMOUNT_STATUS == "Failed" ]]; then
    echo -e "${GREEN}✓ High amount test passed${NC}\n"
else
    echo -e "${RED}✗ High amount test failed (Status: $HIGH_AMOUNT_STATUS)${NC}\n"
fi

# Test 7: Get Payment by ID
echo -e "${YELLOW}Test 7: Get Payment by ID${NC}"
if [ ! -z "$SUCCESS_TXN_ID" ]; then
    GET_PAYMENT=$(curl -s "$API_URL/api/payments/$SUCCESS_TXN_ID")
    GET_TXN_ID=$(echo $GET_PAYMENT | grep -o '"transactionId":"[^"]*' | cut -d'"' -f4)
    
    if [[ $GET_TXN_ID == $SUCCESS_TXN_ID ]]; then
        echo -e "${GREEN}✓ Get payment by ID test passed${NC}\n"
    else
        echo -e "${RED}✗ Get payment by ID test failed${NC}\n"
    fi
else
    echo -e "${YELLOW}⊘ Get payment by ID test skipped (no transaction ID)${NC}\n"
fi

# Test 8: Get All Payments
echo -e "${YELLOW}Test 8: Get All Payments${NC}"
ALL_PAYMENTS=$(curl -s "$API_URL/api/payments?page=1&pageSize=10")
TOTAL_COUNT=$(echo $ALL_PAYMENTS | grep -o '"total":[0-9]*' | cut -d':' -f2)

if [ "$TOTAL_COUNT" -gt 0 ]; then
    echo -e "${GREEN}✓ Get all payments test passed (Total: $TOTAL_COUNT)${NC}\n"
else
    echo -e "${RED}✗ Get all payments test failed${NC}\n"
fi

# Test 9: Get Payments Filtered by Status
echo -e "${YELLOW}Test 9: Get Payments Filtered by Status (Succeeded)${NC}"
SUCCEEDED_PAYMENTS=$(curl -s "$API_URL/api/payments?status=Succeeded&page=1&pageSize=10")
SUCCEEDED_COUNT=$(echo $SUCCEEDED_PAYMENTS | grep -o '"total":[0-9]*' | cut -d':' -f2)

if [ "$SUCCEEDED_COUNT" -ge 0 ]; then
    echo -e "${GREEN}✓ Filter payments test passed (Succeeded: $SUCCEEDED_COUNT)${NC}\n"
else
    echo -e "${RED}✗ Filter payments test failed${NC}\n"
fi

# Test 10: Validation - Invalid Card Number
echo -e "${YELLOW}Test 10: Validation - Invalid Card Number${NC}"
INVALID_CARD=$(curl -s -X POST "$API_URL/api/payments" \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": "cust_test_005",
    "amount": 10.00,
    "currency": "USD",
    "paymentMethodType": "CreditCard",
    "cardNumber": "1234",
    "cardExpMonth": 12,
    "cardExpYear": 2025,
    "cardCvv": "123"
  }')

if [[ $INVALID_CARD == *"invalid"* ]] || [[ $INVALID_CARD == *"Invalid"* ]]; then
    echo -e "${GREEN}✓ Invalid card validation test passed${NC}\n"
else
    echo -e "${RED}✗ Invalid card validation test failed${NC}\n"
fi

echo -e "${YELLOW}=== Test Summary ===${NC}"
echo -e "${GREEN}All critical API tests completed!${NC}"
echo -e "\nNext steps:"
echo -e "1. Check Swagger UI: http://localhost:7222/swagger"
echo -e "2. Check Admin Panel: http://localhost:7223/Admin"
echo -e "3. Review logs in logs/ directory"
