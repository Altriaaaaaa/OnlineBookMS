using Microsoft.EntityFrameworkCore;
using OnlineBookMS.Models;

namespace OnlineBookMS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 用户名唯一索引
            modelBuilder.Entity<User>()
                .HasIndex(u => u.UserName).IsUnique();

            // 邮箱唯一索引
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email).IsUnique();

            // 初始数据（Seed）
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "文学" },
                new Category { Id = 2, Name = "科技" },
                new Category { Id = 3, Name = "历史" },
                new Category { Id = 4, Name = "艺术" }
            );
            modelBuilder.Entity<Book>().HasData(
       new Book
       {
           Id = 1,
           Title = "活着",
           Author = "余华",
           ISBN = "9787506365437",
           Price = 45.00m,
           Stock = 30,
           CategoryId = 1,
           IsDeleted = false,
           Description = "讲述了一个人历经磨难却坚韧活着的故事，是中国当代文学的经典之作。",
           CreatedAt = new DateTime(2024, 1, 1)
       },
       new Book
       {
           Id = 2,
           Title = "三体",
           Author = "刘慈欣",
           ISBN = "9787536692930",
           Price = 68.00m,
           Stock = 25,
           CategoryId = 2,
           IsDeleted = false,
           Description = "中国科幻文学的里程碑，讲述地球文明与三体文明之间的恩怨纠葛。",
           CreatedAt = new DateTime(2024, 1, 2)
       },
       new Book
       {
           Id = 3,
           Title = "人类简史",
           Author = "尤瓦尔·赫拉利",
           ISBN = "9787508660752",
           Price = 75.00m,
           Stock = 20,
           CategoryId = 3,
           IsDeleted = false,
           Description = "从认知革命到科学革命，以宏观视角讲述人类的整个历史。",
           CreatedAt = new DateTime(2024, 1, 3)
       },
       new Book
       {
           Id = 4,
           Title = "百年孤独",
           Author = "加西亚·马尔克斯",
           ISBN = "9787544253994",
           Price = 55.00m,
           Stock = 18,
           CategoryId = 1,
           IsDeleted = false,
           Description = "魔幻现实主义文学的代表作，布恩迪亚家族七代人的传奇故事。",
           CreatedAt = new DateTime(2024, 1, 4)
       },
       new Book
       {
           Id = 5,
           Title = "Python编程：从入门到实践",
           Author = "埃里克·马瑟斯",
           ISBN = "9787115428028",
           Price = 89.00m,
           Stock = 40,
           CategoryId = 2,
           IsDeleted = false,
           Description = "最受欢迎的Python入门教程，理论结合项目实战，适合零基础读者。",
           CreatedAt = new DateTime(2024, 1, 5)
       },
       new Book
       {
           Id = 6,
           Title = "史记",
           Author = "司马迁",
           ISBN = "9787101003048",
           Price = 128.00m,
           Stock = 15,
           CategoryId = 3,
           IsDeleted = false,
           Description = "中国历史上第一部纪传体通史，被鲁迅誉为'史家之绝唱，无韵之离骚'。",
           CreatedAt = new DateTime(2024, 1, 6)
       },
       new Book
       { 
           Id = 7,
           Title = "艺术的故事",
           Author = "贡布里希",
           ISBN = "9787508613642",
           Price = 168.00m,
           Stock = 12,
           CategoryId = 4,
           IsDeleted = false,
           Description = "世界上最著名的艺术通史，从史前洞窟壁画到现代艺术，深入浅出。",
           CreatedAt = new DateTime(2024, 1, 7)
       },
       new Book
       {
           Id = 8,
           Title = "小王子",
           Author = "圣埃克苏佩里",
           ISBN = "9787020042494",
           Price = 32.00m,
           Stock = 50,
           CategoryId = 1,
           IsDeleted = false,
           Description = "一部写给大人看的童话，温柔而深刻，关于爱、责任与生命的意义。",
           CreatedAt = new DateTime(2024, 1, 8)
       },
       new Book
       {
           Id = 9,
           Title = "深度学习",
           Author = "伊恩·古德费洛",
           ISBN = "9787115461476",
           Price = 168.00m,
           Stock = 22,
           CategoryId = 2,
           IsDeleted = false,
           Description = "深度学习领域的权威教材，涵盖神经网络基础到前沿研究方向。",
           CreatedAt = new DateTime(2024, 1, 9)
       }
        );
        // 初始管理员账号（密码：Admin@123456 的MD5）
        modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                UserName = "admin",
                Email = "admin@bookms.com",
                PasswordHash = "7f4a4e5a0b5a9e3d2c1f6b8a0e9d3c7f", // Admin@123456
                NickName = "管理员",
                Role = "Admin",
                CreatedAt = new DateTime(2025, 1, 1)
            });
        }
    }
}