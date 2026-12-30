using ItAssetTracker.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ItAssetTrackerContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ItAssetTrackerConnectionString"), sqlOptions => sqlOptions.EnableRetryOnFailure() ).UseSeeding((context, _) =>
    {
        var testEmployee = context.Set<Employee>().Any();
       

        if (testEmployee == true )
        {

            return;
        }
        System.Console.WriteLine("Seeding database...");
        // Employees
        var maria = new Employee { name = "Maria Lopez", email = "maria.lopez@example.com", department = "Finance", role = Role.employee };
        var daniel = new Employee { name = "Daniel Kim", email = "daniel.kim@example.com", department = "Sales", role = Role.employee };
        var angela = new Employee { name = "Angela Ruiz", email = "angela.ruiz@example.com", department = "HR", role = Role.employee };
        var kevin = new Employee { name = "Kevin Brooks", email = "kevin.brooks@example.com", department = "Marketing", role = Role.employee };
        var rahul = new Employee { name = "Rahul Patel", email = "rahul.patel@example.com", department = "Engineering", role = Role.employee };
        var jordan = new Employee { name = "Jordan Reyes", email = "jordan.reyes@example.com", department = "IT", role = Role.technician };
        var priya = new Employee { name = "Priya Shah", email = "priya.shah@example.com", department = "IT", role = Role.technician };
        var marcus = new Employee { name = "Marcus Hall", email = "marcus.hall@example.com", department = "IT", role = Role.manager };

        context.Set<Employee>().Add(maria);
        context.Set<Employee>().Add(daniel);
        context.Set<Employee>().Add(angela);
        context.Set<Employee>().Add(kevin);
        context.Set<Employee>().Add(rahul);
        context.Set<Employee>().Add(jordan);
        context.Set<Employee>().Add(priya);
        context.Set<Employee>().Add(marcus);

        // Assets
        var lt0142 = new Asset { assetTag = "LT-0142", assetType = "Laptop", make = "Dell", model = "Latitude 5440", purchaseDate = new DateTime(2023, 3, 14),  condition = AssetCondition.inRepair, assignedTo = maria };
        var lt0155 = new Asset { assetTag = "LT-0155", assetType = "Laptop", make = "Lenovo", model = "ThinkPad T14", purchaseDate = new DateTime(2024, 1, 8),  condition = AssetCondition.troubleshooting, assignedTo = daniel };
        var lt0161 = new Asset { assetTag = "LT-0161", assetType = "Laptop", make = "Dell", model = "Latitude 5450", purchaseDate = new DateTime(2024, 6, 3), condition = AssetCondition.noIssue, assignedTo = angela };
        var lt0170 = new Asset { assetTag = "LT-0170", assetType = "Laptop", make = "HP", model = "EliteBook 840", purchaseDate = new DateTime(2024, 9, 16), condition = AssetCondition.noIssue, assignedTo = kevin };
        var lt0178 = new Asset { assetTag = "LT-0178", assetType = "Laptop", make = "Lenovo", model = "ThinkPad X1 Carbon", purchaseDate = new DateTime(2025, 2, 10), condition = AssetCondition.noIssue, assignedTo = rahul };
        var mn0210 = new Asset { assetTag = "MN-0210", assetType = "Monitor", make = "Dell", model = "P2423D", purchaseDate = new DateTime(2023, 5, 22), condition = AssetCondition.noIssue, assignedTo = rahul };
        var mn0214 = new Asset { assetTag = "MN-0214", assetType = "Monitor", make = "LG", model = "27UP850", purchaseDate = new DateTime(2024, 2, 19), condition = AssetCondition.outOfService, assignedTo = null };
        var dk0305 = new Asset { assetTag = "DK-0305", assetType = "Dock", make = "Dell", model = "WD19S", purchaseDate = new DateTime(2023, 11, 2), condition = AssetCondition.noIssue, assignedTo = kevin };

        context.Set<Asset>().Add(lt0142);
        context.Set<Asset>().Add(lt0155);
        context.Set<Asset>().Add(lt0161);
        context.Set<Asset>().Add(lt0170);
        context.Set<Asset>().Add(lt0178);
        context.Set<Asset>().Add(mn0210);
        context.Set<Asset>().Add(mn0214);
        context.Set<Asset>().Add(dk0305);

        // Tickets
        context.Set<Ticket>().Add(new Ticket { ticketNumber = "T-1047", ticketTitle = "Battery won't charge", ticketDescription = "Shows plugged in but stays at 4%.", ticketStatus = TicketStatus.open, createdDate = new DateTime(2026, 12, 10), linkedAsset = lt0142, submittedBy = maria, assignedTo = null });
        context.Set<Ticket>().Add(new Ticket { ticketNumber = "T-1046", ticketTitle = "VPN drops every hour", ticketDescription = "Disconnects about every 60 minutes on Wi-Fi.", ticketStatus = TicketStatus.open, createdDate = new DateTime(2026, 12, 9), linkedAsset = lt0155, submittedBy = daniel, assignedTo = null });
        context.Set<Ticket>().Add(new Ticket { ticketNumber = "T-1045", ticketTitle = "Outlook keeps asking for password", ticketDescription = "Prompts for credentials several times a day.", ticketStatus = TicketStatus.inProgress, createdDate = new DateTime(2026, 12, 8), linkedAsset = lt0155, submittedBy = daniel, assignedTo = jordan });
        context.Set<Ticket>().Add(new Ticket { ticketNumber = "T-1044", ticketTitle = "Shared drive access for new hire", ticketDescription = "New HR hire needs access to the HR share.", ticketStatus = TicketStatus.inProgress, createdDate = new DateTime(2026, 12, 5), linkedAsset = lt0161, submittedBy = angela, assignedTo = priya });
        context.Set<Ticket>().Add(new Ticket { ticketNumber = "T-1042", ticketTitle = "Dock not detecting monitors", ticketDescription = "Neither external monitor shows up through dock.", ticketStatus = TicketStatus.resolved, createdDate = new DateTime(2026, 12, 1), linkedAsset = dk0305, submittedBy = kevin, assignedTo = jordan });
        context.Set<Ticket>().Add(new Ticket { ticketNumber = "T-1041", ticketTitle = "Monitor flickering", ticketDescription = "Screen flickers when brightness is above 50%.", ticketStatus = TicketStatus.resolved, createdDate = new DateTime(2026, 11, 28), linkedAsset = mn0210, submittedBy = rahul, assignedTo = priya });
        context.Set<Ticket>().Add(new Ticket { ticketNumber = "T-0981", ticketTitle = "Keyboard keys sticking", ticketDescription = "E and R keys stick after pressing.", ticketStatus = TicketStatus.resolved, createdDate = new DateTime(2026, 8, 19), linkedAsset = lt0142, submittedBy = maria, assignedTo = jordan });
        context.Set<Ticket>().Add(new Ticket { ticketNumber = "T-0815", ticketTitle = "Won't connect to Wi-Fi", ticketDescription = "Can't see the office network after an update.", ticketStatus = TicketStatus.resolved, createdDate = new DateTime(2026, 3, 4), linkedAsset = lt0142, submittedBy = maria, assignedTo = priya });



        context.SaveChanges();
    })
    .UseAsyncSeeding(async (context, _, cancelationToken) =>
    {

        var testEmployee = await context.Set<Employee>().AnyAsync();
       



        if (testEmployee == true)
        {

            return;
        }

        // Employees
        var maria = new Employee { name = "Maria Lopez", email = "maria.lopez@example.com", department = "Finance", role = Role.employee };
        var daniel = new Employee { name = "Daniel Kim", email = "daniel.kim@example.com", department = "Sales", role = Role.employee };
        var angela = new Employee { name = "Angela Ruiz", email = "angela.ruiz@example.com", department = "HR", role = Role.employee };
        var kevin = new Employee { name = "Kevin Brooks", email = "kevin.brooks@example.com", department = "Marketing", role = Role.employee };
        var rahul = new Employee { name = "Rahul Patel", email = "rahul.patel@example.com", department = "Engineering", role = Role.employee };
        var jordan = new Employee { name = "Jordan Reyes", email = "jordan.reyes@example.com", department = "IT", role = Role.technician };
        var priya = new Employee { name = "Priya Shah", email = "priya.shah@example.com", department = "IT", role = Role.technician };
        var marcus = new Employee { name = "Marcus Hall", email = "marcus.hall@example.com", department = "IT", role = Role.manager };

        context.Set<Employee>().Add(maria);
        context.Set<Employee>().Add(daniel);
        context.Set<Employee>().Add(angela);
        context.Set<Employee>().Add(kevin);
        context.Set<Employee>().Add(rahul);
        context.Set<Employee>().Add(jordan);
        context.Set<Employee>().Add(priya);
        context.Set<Employee>().Add(marcus);

        // Assets
        var lt0142 = new Asset { assetTag = "LT-0142", assetType = "Laptop", make = "Dell", model = "Latitude 5440", purchaseDate = new DateTime(2023, 3, 14), condition = AssetCondition.inRepair, assignedTo = maria };
        var lt0155 = new Asset { assetTag = "LT-0155", assetType = "Laptop", make = "Lenovo", model = "ThinkPad T14", purchaseDate = new DateTime(2024, 1, 8), condition = AssetCondition.troubleshooting, assignedTo = daniel };
        var lt0161 = new Asset { assetTag = "LT-0161", assetType = "Laptop", make = "Dell", model = "Latitude 5450", purchaseDate = new DateTime(2024, 6, 3), condition = AssetCondition.noIssue, assignedTo = angela };
        var lt0170 = new Asset { assetTag = "LT-0170", assetType = "Laptop", make = "HP", model = "EliteBook 840", purchaseDate = new DateTime(2024, 9, 16), condition = AssetCondition.noIssue, assignedTo = kevin };
        var lt0178 = new Asset { assetTag = "LT-0178", assetType = "Laptop", make = "Lenovo", model = "ThinkPad X1 Carbon", purchaseDate = new DateTime(2025, 2, 10), condition = AssetCondition.noIssue, assignedTo = rahul };
        var mn0210 = new Asset { assetTag = "MN-0210", assetType = "Monitor", make = "Dell", model = "P2423D", purchaseDate = new DateTime(2023, 5, 22), condition = AssetCondition.noIssue, assignedTo = rahul };
        var mn0214 = new Asset { assetTag = "MN-0214", assetType = "Monitor", make = "LG", model = "27UP850", purchaseDate = new DateTime(2024, 2, 19), condition = AssetCondition.outOfService, assignedTo = null };
        var dk0305 = new Asset { assetTag = "DK-0305", assetType = "Dock", make = "Dell", model = "WD19S", purchaseDate = new DateTime(2023, 11, 2), condition = AssetCondition.noIssue, assignedTo = kevin };

        context.Set<Asset>().Add(lt0142);
        context.Set<Asset>().Add(lt0155);
        context.Set<Asset>().Add(lt0161);
        context.Set<Asset>().Add(lt0170);
        context.Set<Asset>().Add(lt0178);
        context.Set<Asset>().Add(mn0210);
        context.Set<Asset>().Add(mn0214);
        context.Set<Asset>().Add(dk0305);

        // Tickets
        context.Set<Ticket>().Add(new Ticket { ticketNumber = "T-1047", ticketTitle = "Battery won't charge", ticketDescription = "Shows plugged in but stays at 4%.", ticketStatus = TicketStatus.open, createdDate = new DateTime(2026, 12, 10), linkedAsset = lt0142, submittedBy = maria, assignedTo = null });
        context.Set<Ticket>().Add(new Ticket { ticketNumber = "T-1046", ticketTitle = "VPN drops every hour", ticketDescription = "Disconnects about every 60 minutes on Wi-Fi.", ticketStatus = TicketStatus.open, createdDate = new DateTime(2026, 12, 9), linkedAsset = lt0155, submittedBy = daniel, assignedTo = null });
        context.Set<Ticket>().Add(new Ticket { ticketNumber = "T-1045", ticketTitle = "Outlook keeps asking for password", ticketDescription = "Prompts for credentials several times a day.", ticketStatus = TicketStatus.inProgress, createdDate = new DateTime(2026, 12, 8), linkedAsset = lt0155, submittedBy = daniel, assignedTo = jordan });
        context.Set<Ticket>().Add(new Ticket { ticketNumber = "T-1044", ticketTitle = "Shared drive access for new hire", ticketDescription = "New HR hire needs access to the HR share.", ticketStatus = TicketStatus.inProgress, createdDate = new DateTime(2026, 12, 5), linkedAsset = lt0161, submittedBy = angela, assignedTo = priya });
        context.Set<Ticket>().Add(new Ticket { ticketNumber = "T-1042", ticketTitle = "Dock not detecting monitors", ticketDescription = "Neither external monitor shows up through dock.", ticketStatus = TicketStatus.resolved, createdDate = new DateTime(2026, 12, 1), linkedAsset = dk0305, submittedBy = kevin, assignedTo = jordan });
        context.Set<Ticket>().Add(new Ticket { ticketNumber = "T-1041", ticketTitle = "Monitor flickering", ticketDescription = "Screen flickers when brightness is above 50%.", ticketStatus = TicketStatus.resolved, createdDate = new DateTime(2026, 11, 28), linkedAsset = mn0210, submittedBy = rahul, assignedTo = priya });
        context.Set<Ticket>().Add(new Ticket { ticketNumber = "T-0981", ticketTitle = "Keyboard keys sticking", ticketDescription = "E and R keys stick after pressing.", ticketStatus = TicketStatus.resolved, createdDate = new DateTime(2026, 8, 19), linkedAsset = lt0142, submittedBy = maria, assignedTo = jordan });
        context.Set<Ticket>().Add(new Ticket { ticketNumber = "T-0815", ticketTitle = "Won't connect to Wi-Fi", ticketDescription = "Can't see the office network after an update.", ticketStatus = TicketStatus.resolved, createdDate = new DateTime(2026, 3, 4), linkedAsset = lt0142, submittedBy = maria, assignedTo = priya });

        await context.SaveChangesAsync(cancelationToken);


    }
    ))
    ;
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapStaticAssets();
app.MapFallbackToFile("index.html");
app.UseAuthorization();

app.MapControllers();

app.Run();
