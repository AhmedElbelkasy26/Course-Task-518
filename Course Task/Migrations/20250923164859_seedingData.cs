using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Course_Task.Migrations
{
    /// <inheritdoc />
    public partial class seedingData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Programming" },
                    { 2, "Web Development" },
                    { 3, "Data Science & AI" },
                    { 4, "Cloud & Networking" },
                    { 5, "Cybersecurity" },
                    { 6, "Mobile & Game Development" },
                    { 7, "Business & Management" },
                    { 8, "Design & UX" },
                    { 9, "Emerging Technologies" }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "CategoryId", "Description", "ImgUrl", "Title" },
                values: new object[,]
                {
                    { 1, 1, "Learn the basics of programming with hands-on coding exercises.", "1.jpg", "Introduction to Programming" },
                    { 2, 2, "A beginner-friendly introduction to building websites.", "2.jpg", "Web Development Basics" },
                    { 3, 3, "Explore the fundamentals of data science and analysis.", "3.jpg", "Data Science Fundamentals" },
                    { 4, 3, "Understand AI concepts and applications.", "4.jpg", "Artificial Intelligence" },
                    { 5, 3, "Dive into machine learning algorithms and models.", "5.jpg", "Machine Learning" },
                    { 6, 4, "Get started with cloud computing technologies.", "6.jpg", "Cloud Computing" },
                    { 7, 1, "Design and implement efficient databases.", "7.jpg", "Database Design" },
                    { 8, 5, "Learn the essentials of cybersecurity.", "8.jpg", "Cybersecurity Essentials" },
                    { 9, 6, "Create mobile apps for Android and iOS platforms.", "9.jpg", "Mobile App Development" },
                    { 10, 6, "Discover how to build games from scratch.", "10.jpg", "Game Development" },
                    { 11, 7, "Master digital marketing strategies and tools.", "11.jpg", "Digital Marketing" },
                    { 12, 8, "Design intuitive user interfaces and experiences.", "12.jpg", "UX/UI Design" },
                    { 13, 7, "Analyze business data for informed decision-making.", "13.jpg", "Business Analytics" },
                    { 14, 7, "Manage projects effectively using modern methodologies.", "14.jpg", "Project Management" },
                    { 15, 4, "Understand how computer networks function.", "15.jpg", "Computer Networks" },
                    { 16, 1, "Study the core functions of operating systems.", "16.jpg", "Operating Systems" },
                    { 17, 1, "Learn software testing principles and practices.", "17.jpg", "Software Testing" },
                    { 18, 2, "Design scalable and efficient APIs.", "1.jpg", "API Design" },
                    { 19, 9, "Get introduced to IoT and its real-world applications.", "2.jpg", "Internet of Things (IoT)" },
                    { 20, 9, "Explore blockchain technology and smart contracts.", "3.jpg", "Blockchain Technology" },
                    { 21, 3, "Work with large datasets and big data tools.", "4.jpg", "Big Data Analysis" },
                    { 22, 5, "Understand ethical hacking and penetration testing.", "5.jpg", "Ethical Hacking" },
                    { 23, 9, "Intro to robotics and automation.", "6.jpg", "Robotics" },
                    { 24, 3, "Process and analyze human language with NLP.", "7.jpg", "Natural Language Processing" },
                    { 25, 2, "Build full stack web applications from front to back.", "8.jpg", "Full Stack Development" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 9);
        }
    }
}
