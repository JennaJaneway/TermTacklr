using TermTacklr.Data;
using TermTacklr.Models;

namespace TermTacklr.Views;

[QueryProperty(nameof(CourseId), "courseId")]
public partial class CoursePage : ContentPage
{
    private readonly DatabaseService _databaseService;
    private List<Term> _terms = new();

    private int _courseId;

    public string CourseId
    {
        set
        {
            _courseId = int.Parse(value);
        }
    }

    public CoursePage(DatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
    }
    private async Task LoadCourse()
    {
        var course = await _databaseService.GetCourseAsync(_courseId);

        if (course == null)
            return;

        CourseTitleEntry.Text = course.CourseTitle;

        StartDatePicker.Date = course.StartDate;
        EndDatePicker.Date = course.EndDate;
        DueDatePicker.Date = course.DueDate;

        StatusPicker.SelectedItem = course.Status;
        TermPicker.SelectedItem = _terms.FirstOrDefault(t => t.Id == course.TermId);

        InstructorNameEntry.Text = course.InstructorName;
        InstructorPhoneEntry.Text = course.InstructorPhone;
        InstructorEmailEntry.Text = course.InstructorEmail;

        NotesEditor.Text = course.Notes;

        StartNotificationCheckBox.IsChecked = course.StartNotificationEnabled;
        EndNotificationCheckBox.IsChecked = course.EndNotificationEnabled;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _terms = await _databaseService.GetTermsAsync();

        TermPicker.ItemsSource = _terms;
        TermPicker.ItemDisplayBinding = new Binding("TermTitle");

        if (_courseId != 0)
        {
            await LoadCourse();
        }
    }

    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CourseTitleEntry.Text))
        {
            await DisplayAlert("Missing Information", "Please enter a course title.", "OK");
            return;
        }

        if (TermPicker.SelectedItem == null)
        {
            await DisplayAlert("Missing Information", "Please select a term.", "OK");
            return;
        }

        if (StatusPicker.SelectedItem == null)
        {
            await DisplayAlert("Missing Information", "Please select a course status.", "OK");
            return;
        }

        if (EndDatePicker.Date < StartDatePicker.Date)
        {
            await DisplayAlert("Invalid Dates", "The end date cannot be before the start date.", "OK");
            return;
        }

        Term selectedTerm = (Term)TermPicker.SelectedItem;

        Course course = new Course
        {
            Id = _courseId,
            TermId = selectedTerm.Id,
            CourseTitle = CourseTitleEntry.Text,
            StartDate = StartDatePicker.Date,
            EndDate = EndDatePicker.Date,
            DueDate = DueDatePicker.Date,
            Status = StatusPicker.SelectedItem.ToString() ?? string.Empty,
            InstructorName = InstructorNameEntry.Text ?? string.Empty,
            InstructorPhone = InstructorPhoneEntry.Text ?? string.Empty,
            InstructorEmail = InstructorEmailEntry.Text ?? string.Empty,
            Notes = NotesEditor.Text ?? string.Empty,
            StartNotificationEnabled = StartNotificationCheckBox.IsChecked,
            EndNotificationEnabled = EndNotificationCheckBox.IsChecked
        };

        await _databaseService.SaveCourseAsync(course);

        await DisplayAlert("Saved", "Course saved successfully.", "OK");

        await Shell.Current.GoToAsync("..");
    }

    private async void DeleteButton_Clicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert(
            "Delete Course",
            "Are you sure you want to delete this course?",
            "Yes",
            "No");

        if (!confirm)
            return;

        var course = await _databaseService.GetCourseAsync(_courseId);

        if (course != null)
        {
            await _databaseService.DeleteCourseAsync(course);
        }

        await Shell.Current.GoToAsync("..");
    }

    private async void CancelButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}