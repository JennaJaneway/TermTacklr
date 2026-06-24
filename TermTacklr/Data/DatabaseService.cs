using SQLite;
using TermTacklr.Models;

namespace TermTacklr.Data
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        public DatabaseService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Term>().Wait();
            _database.CreateTableAsync<Course>().Wait();
            _database.CreateTableAsync<Assessment>().Wait();
            SeedSampleData();
        }

        public Task<Course> GetCourseAsync(int id)
        {
            return _database.Table<Course>()
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();
        }

        public Task<List<Term>> GetTermsAsync()
        {
            return _database.Table<Term>().ToListAsync();
        }

        public Task<int> SaveTermAsync(Term term)
        {
            if (term.Id != 0)
            {
                return _database.UpdateAsync(term);
            }

            return _database.InsertAsync(term);
        }

        public Task<Term> GetTermAsync(int id)
        {
            return _database.Table<Term>()
                .Where(t => t.Id == id)
                .FirstOrDefaultAsync();
        }

        public Task<int> DeleteTermAsync(Term term)
        {
            return _database.DeleteAsync(term);
        }

        public Task<List<Course>> GetCoursesAsync()
        {
            return _database.Table<Course>()
                .OrderBy(c => c.CourseTitle)
                .ToListAsync();
        }

        public Task<List<Course>> GetCoursesByTermAsync(int termId)
        {
            return _database.Table<Course>()
                .Where(c => c.TermId == termId)
                .ToListAsync();
        }

        public Task<int> SaveCourseAsync(Course course)
        {
            if (course.Id != 0)
            {
                return _database.UpdateAsync(course);
            }

            return _database.InsertAsync(course);
        }

        public Task<int> DeleteCourseAsync(Course course)
        {
            return _database.DeleteAsync(course);
        }

        public Task<List<Assessment>> GetAssessmentsByCourseAsync(int courseId)
        {
            return _database.Table<Assessment>()
                .Where(a => a.CourseId == courseId)
                .ToListAsync();
        }

        public Task<Assessment> GetAssessmentAsync(int id)
        {
            return _database.Table<Assessment>()
                .Where(a => a.Id == id)
                .FirstOrDefaultAsync();
        }

        public Task<int> SaveAssessmentAsync(Assessment assessment)
        {
            if (assessment.Id != 0)
            {
                return _database.UpdateAsync(assessment);
            }

            return _database.InsertAsync(assessment);
        }

        public Task<int> DeleteAssessmentAsync(Assessment assessment)
        {
            return _database.DeleteAsync(assessment);
        }

        // Required method to seed sample data for testing purposes
        private void SeedSampleData()
        {
            int termCount = _database.Table<Term>().CountAsync().Result;

            if (termCount > 0)
            {
                return;
            }

            var term = new Term
            {
                TermTitle = "Sample Term 1",
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddMonths(6)
            };

            _database.InsertAsync(term).Wait();

            var course = new Course
            {
                TermId = term.Id,
                CourseTitle = "Sample Geometry Course",
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddMonths(1),
                DueDate = DateTime.Today.AddMonths(1),
                Status = "Active",
                InstructorName = "Anika Patel",
                InstructorPhone = "555-123-4567",
                InstructorEmail = "anika.patel@strimeuniversity.edu",
                Notes = "Sample course notes."
            };

            _database.InsertAsync(course).Wait();

            var objectiveAssessment = new Assessment
            {
                CourseId = course.Id,
                AssessmentName = "Sample Objective Assessment",
                AssessmentType = "Objective Assessment",
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(14)
            };

            _database.InsertAsync(objectiveAssessment).Wait();

            var performanceAssessment = new Assessment
            {
                CourseId = course.Id,
                AssessmentName = "Sample Performance Assessment",
                AssessmentType = "Performance Assessment",
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(21)
            };

            _database.InsertAsync(performanceAssessment).Wait();
        }

    }

}
