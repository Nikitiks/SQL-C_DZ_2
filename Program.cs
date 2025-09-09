namespace SQL_C_DZ_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
                List<Group> Groups = new List<Group>
            {
                new Group("ПВ412", 5, 2021),
                new Group("ПР320", 4, 2020),
                new Group("ЭК219", 3, 2019)
            };

                List<Department> Departments = new List<Department>
            {
                new Department(150000m, "Кафедра информатики"),
                new Department(200000m, "Кафедра математики"),
                new Department(100000m, "Кафедра экономики")
            };

                List<Faculty> Faculties = new List<Faculty>
            {
                new Faculty("Факультет информационных технологий"),
                new Faculty("Факультет прикладной математики"),
                new Faculty("Факультет экономики и менеджмента")
            };

                List<Teacher> Teachers = new List<Teacher>
            {
                new Teacher(new DateOnly(2015, 9, 1), "Александр", 5000m, 30000m, "Иванов"),
                new Teacher(new DateOnly(2018, 2, 15), "Мария", 3000m, 25000m, "Петрова"),
                new Teacher(new DateOnly(2020, 6, 10), "Дмитрий", 0m, 20000m, "Сидоров")
            };

            using (DbAcademyContext db = new DbAcademyContext())
            {
                db.AddRange(Teachers);
                db.AddRange(Groups);
                db.AddRange(Departments);
                db.AddRange(Faculties);

                db.SaveChanges();
            }
        }
    }
}
