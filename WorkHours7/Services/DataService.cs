using HelperExtensions;
using HelperMethods;
using SqlCommands.Commands;
using SqlCommands.Core;
using SqlCommands.Factories;
using System.IO;
using System.Reflection;
using WorkHours7.Models;

namespace WorkHours7.Services;

public static class DataService
{
    private static Settings Settings;
    private static readonly SqlClient SqlClient;

    static DataService()
    {
        string databasePath = Path.Combine(DirectoryMethods.GetParentDirectory(Assembly.GetExecutingAssembly().Location), @"Resources\timesheet.s3db");

        if (File.Exists(databasePath))
        {
            SqlClient = SqlClientFactory.CreateSqliteClient($"DataSource={databasePath}");
            return;
        }

        DirectoryMethods.Create(DirectoryMethods.GetParentDirectory(databasePath));
        SqlClient = SqlClientFactory.CreateSqliteClient(databasePath, false);
        SqlClient.CreateTable<TimeEntry>();
        SqlClient.CreateTable<Settings>();
        SqlClient.Insert(new Settings
        {
            BalanceStartDate = DateTimeMethods.GetFirstDayOfMonth(),
            ShouldCalculateExtraHours = true,
            TargetBalanceDeadline = DateTimeMethods.GetLastDayOfMonth()
        });
        SqlClient.RunCommands(
            new SqlCommand("CREATE TABLE Version (Id INTEGER DEFAULT 1 NOT NULL);", []),
            new("INSERT INTO Version (Id) VALUES (1);", []));
    }

    #region Public Methods

    #region GetSettings
    /// <summary>
    /// Retrieves the application settings from the database.
    /// </summary>
    /// <returns></returns>
    public static Settings GetSettings() => 
        Settings ??= SqlClient.SelectFirst<Settings>();
    #endregion

    #region GetTimeEntries
    /// <summary>
    /// Retrieves time entries within the specified date range.
    /// </summary>
    /// <param name="startDate"></param>
    /// <param name="endDate"></param>
    /// <returns></returns>
    public static IEnumerable<TimeEntry> GetTimeEntries(DateTime startDate, DateTime endDate)
    {
        if (startDate > endDate)
            return [];

        startDate = startDate.Date;
        endDate = endDate.Date;

        SqlParameter[] parameters = [
            new("@startDate", startDate),
            new("@endDate", endDate)
        ];

        List<TimeEntry> results = SqlClient.Select<TimeEntry>(filter: new("Date BETWEEN @startDate AND @endDate", parameters)).ToList();
        int totalDays = (int)(endDate - startDate).TotalDays + 1;
        List<TimeEntry> timeEntries = new(totalDays);
        int resultIndex = 0;

        for (int i = 0; i < totalDays; i++)
        {
            DateTime currentDate = startDate.AddDays(i);

            if (resultIndex < results.Count && results[resultIndex].Date == currentDate)
            {
                TimeEntry result = results[resultIndex];
                result.WorkedTime = DateTimeMethods.RoundToMinutes(result.WorkedTime);

                timeEntries.Add(result);
                resultIndex++;
            }
            else
                timeEntries.Add(new()
                {
                    Date = currentDate,
                    WorkedTime = TimeSpan.Zero,
                    CreditedTime = currentDate.IsWeekend() ? Constants.FullDayTime : TimeSpan.Zero
                });
        }

        return timeEntries;
    }
    #endregion

    #region GetTimeEntry
    /// <summary>
    /// Retrieves a single time entry for the specified date.
    /// </summary>
    /// <param name="date"></param>
    /// <returns></returns>
    public static TimeEntry GetTimeEntry(DateTime date) =>
        SqlClient.SelectFirst<TimeEntry>(filter: new("Date = @date", [new("@date", date.Date)])) ?? new TimeEntry { Date = date.Date };
    #endregion

    #region SaveSettings
    /// <summary>
    /// Saves the application settings to the database.
    /// </summary>
    public static void SaveSettings() =>
        SqlClient.Update(Settings, new("1 = 1", []));
    #endregion

    #region SaveTimeEntries
    /// <summary>
    /// Saves multiple time entries to the database.
    /// </summary>
    /// <param name="timeEntries"></param>
    public static void SaveTimeEntries(IEnumerable<TimeEntry> timeEntries) =>
        timeEntries.ForEach(SaveTimeEntry);
    #endregion

    #region SaveTimeEntry
    /// <summary>
    /// Saves a single time entry to the database.
    /// </summary>
    /// <param name="timeEntry"></param>
    public static void SaveTimeEntry(TimeEntry timeEntry)
    {
        if (timeEntry.WorkedTime == TimeSpan.Zero
            && (timeEntry.CreditedTime == TimeSpan.Zero || timeEntry.CreditedTime == Constants.FullDayTime && timeEntry.Date.IsWeekend())
            && !timeEntry.IsTimerRunning)
            SqlClient.Delete(timeEntry);
        else
            SqlClient.Upsert(timeEntry);
    }
    #endregion

    #endregion
}