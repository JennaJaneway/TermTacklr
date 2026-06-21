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

    }

}
