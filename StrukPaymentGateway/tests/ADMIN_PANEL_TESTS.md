# Admin Panel Manual Test Checklist

## Dashboard Tests (http://localhost:7223/Admin)

- [ ] Dashboard loads without errors
- [ ] Total Transactions count is correct
- [ ] Succeeded count matches database
- [ ] Failed count matches database
- [ ] Total Volume calculation is correct (sum of succeeded transactions)
- [ ] Recent transactions table shows last 10 transactions
- [ ] Clicking transaction ID navigates to detail page
- [ ] "View All Transactions" button works
- [ ] Status badges show correct colors (green=succeeded, red=failed, yellow=pending, blue=processing)
- [ ] Sidebar navigation highlights Dashboard as active

## Transactions List Tests (http://localhost:7223/Admin/Transactions)

- [ ] Transactions list loads all transactions
- [ ] Pagination works (Next/Previous buttons)
- [ ] Page size selector changes results (10, 25, 50, 100)
- [ ] Status filter works (Pending, Processing, Succeeded, Failed)
- [ ] "Clear" button resets filters
- [ ] Transaction details show correct data
- [ ] Card numbers are masked (••••1234)
- [ ] Created/Completed timestamps display correctly
- [ ] "View" button navigates to detail page
- [ ] Sidebar navigation highlights Transactions as active

## Transaction Detail Tests (http://localhost:7223/Admin/Transactions/{id})

- [ ] Transaction detail page loads
- [ ] All transaction fields display correctly
- [ ] Status badge shows correct color
- [ ] Amount displays with currency
- [ ] Card number is masked
- [ ] Created At timestamp is correct
- [ ] Completed At timestamp is correct (or shows "Not completed")
- [ ] Metadata JSON displays for failed transactions
- [ ] "Back to List" button works
- [ ] "View All Transactions" button works
- [ ] "Go to Dashboard" button works
- [ ] Invalid transaction ID shows 404 error

## Responsive Design Tests

- [ ] Dashboard works on desktop (1920x1080)
- [ ] Dashboard works on tablet (768x1024)
- [ ] Dashboard works on mobile (375x667)
- [ ] Sidebar collapses on mobile
- [ ] Tables scroll horizontally on mobile
- [ ] Buttons are clickable on touch devices

## Performance Tests

- [ ] Dashboard loads in < 2 seconds with 100 transactions
- [ ] Transactions list loads in < 2 seconds with 100 transactions
- [ ] Pagination doesn't reload entire page
- [ ] Filtering is responsive
