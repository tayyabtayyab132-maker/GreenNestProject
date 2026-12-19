# GreenNest Testing Report
Automated: xUnit suite in `tests/GreenNest.Tests` covering cart calculations,
delivery-fee rules, product availability, invalid quantities, stock validation,
review eligibility, rating bounds, order-number format, slug generation, admin-role
check and order-item snapshot totals. Run: `dotnet test GreenNest.sln -c Release`.
Order creation/cancellation stock logic lives in `OrderService` (transactional) and
is exercised manually below; role authorization is enforced by `[Authorize(Roles)]`
on the Admin Area and verified manually (customer/admin/anonymous checks).
Manual cases: register/login/logout + wrong password + lockout; profile/address CRUD;
change password; admin product/category CRUD + image upload type/size rejection;
search/filter/sort/pagination; plant-care filters; cart add/update/remove + over-stock
rejection; checkout saved/new address; COD order placement, stock reduction, unique
order number; customer cancel restores stock; admin status flow incl. Delivered marks
payment Paid; review only after purchase, duplicate blocked, moderation approve/delete;
dashboard/report totals; Docker `docker compose up --build` then http://localhost:8081,
`docker compose ps`, restart persistence of volumes.
