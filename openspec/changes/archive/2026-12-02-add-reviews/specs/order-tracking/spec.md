# Spec Delta

## MODIFIED Requirements

### Requirement: The selected order shows its details and status history
For the selected Order, My Orders SHALL show "Ship to" with the address and province; its Item subtotal, Shipping fee and Order total; its items (Product · Qty · Unit price, at the stored price · Review, as the `review-posting` capability sets it); and its status history (Status · Date and time, oldest first) (FR-21).

#### Scenario: History of a delivered order
- **GIVEN** an Order that went Placed, Packed, Shipped and Delivered
- **WHEN** the Buyer selects it
- **THEN** the history lists those four statuses with their dates and times, oldest first

#### Scenario: Items with their Review column
- **GIVEN** a Completed Order with two items, one already reviewed
- **WHEN** the Buyer selects it
- **THEN** the items grid lists both with Product, Qty and Unit price, one showing [Review] and the other "Reviewed"
