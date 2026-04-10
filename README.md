# Stripe Web App — ASP.NET Core MVC E-Commerce

An e-commerce web application with **Stripe payment integration** built with ASP.NET Core 8 MVC and Entity Framework Core.

## Tech Stack

- **ASP.NET Core 8** — MVC framework
- **Entity Framework Core 8** — ORM / database
- **SQL Server (LocalDB)** — database
- **Stripe.net** — payment processing
- **Bootstrap 5** — responsive UI

## Features

- Product catalog with images
- Stripe Checkout integration
- Payment processing (test mode)
- Success and Cancel pages
- Seed data with sample products
- Async database operations

## Project Structure

```
StripeWebApp/
├── Controllers/
│   └── PaymentController.cs     # Index, CreateCheckout, Success, Cancel
├── Data/
│   └── AppDbContext.cs           # DbContext + seed data
├── Models/
│   └── Item.cs                   # Product model (Name, ImageUrl, PriceId)
├── Views/
│   └── Payment/
│       ├── Index.cshtml          # Product grid with Checkout buttons
│       ├── Success.cshtml        # Payment success page
│       └── Cancel.cshtml         # Payment cancelled page
├── Program.cs                    # App config + Stripe API key
└── appsettings.json              # Stripe key + DB connection
```

## How to Run

1. Clone the repo
2. Add your Stripe Secret Key in `appsettings.json`
3. Create products in Stripe Dashboard and update PriceIds in `Data/AppDbContext.cs`
4. Run migrations:
```bash
dotnet ef database update
dotnet run
```

5. Test with Stripe test card: `4242 4242 4242 4242`

## Author

**Houssame El Bandoudi** — [GitHub](https://github.com/HOUSSAMEELBANDOUDI)
