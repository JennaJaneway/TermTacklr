using TermTacklr.Data;
using TermTacklr.Models;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using TermTacklr.Services;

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

        if (string.IsNullOrWhiteSpace(InstructorNameEntry.Text))
        {
            await DisplayAlert("Missing Information", "Please enter the instructor's name.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(InstructorPhoneEntry.Text))
        {
            await DisplayAlert("Missing Information", "Please enter the instructor's phone number.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(InstructorEmailEntry.Text))
        {
            await DisplayAlert("Missing Information", "Please enter the instructor's email address.", "OK");
            return;
        }

        if (!InstructorEmailEntry.Text.Contains("@") || !InstructorEmailEntry.Text.Contains("."))
        {
            await DisplayAlert("Invalid Email", "Please enter a valid instructor email address.", "OK");
            return;
        }

        Term selectedTerm = (Term)TermPicker.SelectedItem;

        // Only enforce the limit when creating a NEW course
        if (_courseId == 0)
        {
            var existingCourses = await _databaseService.GetCoursesByTermAsync(selectedTerm.Id);

            if (existingCourses.Count >= 6)
            {
                await DisplayAlert(
                    "Course Limit Reached",
                    "A term may contain a maximum of six courses.",
                    "OK");

                return;
            }
        }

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

        if (course.StartNotificationEnabled)
        {
            await NotificationService.RequestPermission();

            NotificationService.ScheduleCourseNotification(
                course.Id * 10 + 1,
                "Course Starting",
                $"{course.CourseTitle} starts today.",
                course.StartDate.Date.AddHours(8));
        }

        if (course.EndNotificationEnabled)
        {
            await NotificationService.RequestPermission();

            NotificationService.ScheduleCourseNotification(
                course.Id * 10 + 2,
                "Course Ending",
                $"{course.CourseTitle} ends today.",
                course.EndDate.Date.AddHours(8));
        }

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

    private async void ShareNotesButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NotesEditor.Text))
        {
            await DisplayAlert("No Notes", "There are no notes to share.", "OK");
            return;
        }

        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Title = "Course Notes",
            Text = NotesEditor.Text
        });
    }

    private async void CancelButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}