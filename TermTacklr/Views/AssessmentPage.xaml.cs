using Microsoft.Maui.ApplicationModel.DataTransfer;
using TermTacklr.Data;
using TermTacklr.Models;
using TermTacklr.Services;

namespace TermTacklr.Views;

[QueryProperty(nameof(AssessmentId), "assessmentId")]
public partial class AssessmentPage : ContentPage
{
    private readonly DatabaseService _databaseService;
    private List<Course> courses = new();
    private int _assessmentId;

    public string AssessmentId
    {
        set
        {
            _assessmentId = int.Parse(value);
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadCourses();

        if (_assessmentId != 0)
        {
            await LoadAssessment();
        }
    }

    private async Task LoadCourses()
    {
        courses = await _databaseService.GetCoursesAsync();

        CoursePicker.ItemsSource = courses;
    }

    private async Task LoadAssessment()
    {
        var assessment = await _databaseService.GetAssessmentAsync(_assessmentId);

        if (assessment == null)
            return;

        AssessmentNameEntry.Text = assessment.AssessmentName;
        AssessmentTypePicker.SelectedItem = assessment.AssessmentType;
        StartNotificationCheckBox.IsChecked = assessment.StartNotificationEnabled;
        EndNotificationCheckBox.IsChecked = assessment.EndNotificationEnabled;
        StartDatePicker.Date = assessment.StartDate;
        EndDatePicker.Date = assessment.EndDate;

        var selectedCourse = courses.FirstOrDefault(c => c.Id == assessment.CourseId);

        if (selectedCourse != null)
        {
            CoursePicker.SelectedItem = selectedCourse;
        }
    }

    public AssessmentPage(DatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
    }


    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        if (CoursePicker.SelectedItem is not Course selectedCourse)
        {
            await DisplayAlert("Missing Course", "Please select a course.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(AssessmentNameEntry.Text))
        {
            await DisplayAlert("Missing Information", "Please enter an assessment name.", "OK");
            return;
        }

        if (AssessmentTypePicker.SelectedItem == null)
        {
            await DisplayAlert("Missing Information", "Please select an assessment type.", "OK");
            return;
        }

        if (EndDatePicker.Date < StartDatePicker.Date)
        {
            await DisplayAlert("Invalid Dates", "The end date cannot be before the start date.", "OK");
            return;
        }

        // Assessment limits ONLY when creating a new assessment
        if (_assessmentId == 0)
        {
            var existingAssessments = await _databaseService.GetAssessmentsByCourseAsync(selectedCourse.Id);
            string selectedType = AssessmentTypePicker.SelectedItem.ToString() ?? string.Empty;

            if (existingAssessments.Count >= 2)
            {
                await DisplayAlert(
                    "Assessment Limit Reached",
                    "Each course can only have two assessments: one Objective Assessment and one Performance Assessment.",
                    "OK");
                return;
            }

            if (existingAssessments.Any(a => a.AssessmentType == selectedType))
            {
                await DisplayAlert(
                    "Duplicate Assessment Type",
                    $"This course already has a {selectedType}. Each course can only have one Objective Assessment and one Performance Assessment.",
                    "OK");
                return;
            }
        }

        Assessment assessment = new Assessment
        {
            Id = _assessmentId,
            CourseId = selectedCourse.Id,
            AssessmentName = AssessmentNameEntry.Text.Trim(),
            AssessmentType = AssessmentTypePicker.SelectedItem?.ToString() ?? string.Empty,
            StartDate = StartDatePicker.Date,
            EndDate = EndDatePicker.Date,
            StartNotificationEnabled = StartNotificationCheckBox.IsChecked,
            EndNotificationEnabled = EndNotificationCheckBox.IsChecked
        };

        await _databaseService.SaveAssessmentAsync(assessment);

        if (assessment.StartNotificationEnabled)
        {
            await NotificationService.RequestPermission();

            NotificationService.ScheduleCourseNotification(
                assessment.Id * 10 + 3,
                "Assessment Starting",
                $"{assessment.AssessmentName} starts today.",
                assessment.StartDate.Date.AddHours(8));
        }

        if (assessment.EndNotificationEnabled)
        {
            await NotificationService.RequestPermission();

            NotificationService.ScheduleCourseNotification(
                assessment.Id * 10 + 4,
                "Assessment Ending",
                $"{assessment.AssessmentName} ends today.",
                assessment.EndDate.Date.AddHours(8));
        }

        await DisplayAlert("Saved", "Assessment saved successfully.", "OK");

        await Shell.Current.GoToAsync("..");
    }

    private async void DeleteButton_Clicked(object sender, EventArgs e)
    {
        if (_assessmentId == 0)
        {
            await DisplayAlert("Delete Assessment", "This assessment has not been saved yet.", "OK");
            return;
        }

        bool confirm = await DisplayAlert(
            "Delete Assessment",
            "Are you sure you want to delete this assessment?",
            "Yes",
            "No");

        if (!confirm)
            return;

        var assessment = await _databaseService.GetAssessmentAsync(_assessmentId);

        if (assessment != null)
        {
            await _databaseService.DeleteAssessmentAsync(assessment);
        }

        await DisplayAlert("Deleted", "Assessment deleted successfully.", "OK");

        await Shell.Current.GoToAsync("..");
    }

    private async void CancelButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}