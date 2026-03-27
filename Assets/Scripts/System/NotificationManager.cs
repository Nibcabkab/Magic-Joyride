using System.Collections;
using Unity.Notifications.Android;
using UnityEngine;

public class NotificationManager : MonoBehaviour
{
    bool notificationsAllowed = false;
    bool notificationSent = false;

    void Start()
    {
        SetupNotifications();

        if (PlayerPrefs.GetInt("NotificationPermissionAsked") == 0)
        {
            RequestPermissions();
        }

        notificationsAllowed = PlayerPrefs.GetInt("NotificationsAllowed") == 1;
    }

    private void Update()
    {
        if (notificationsAllowed && !notificationSent)
        {
            SendExampleNotification();
            notificationSent = true;
        }
    }

    void SetupNotifications()
    {
        var group = new AndroidNotificationChannelGroup()
        {
            Id = "Main",
            Name = "Main notifications",
        };
        AndroidNotificationCenter.RegisterNotificationChannelGroup(group);

        var channel = new AndroidNotificationChannel()
        {
            Id = "test_id",
            Name = "Test Channel",
            Importance = Importance.Default,
            Description = "Test notifications",
            Group = "Main",
        };
        AndroidNotificationCenter.RegisterNotificationChannel(channel);
    }

    void RequestPermissions()
    {
        StartCoroutine(RequestNotificationPermission());
    }

    public IEnumerator RequestNotificationPermission()
    {
        var request = new PermissionRequest();
        while (request.Status == PermissionStatus.RequestPending)
            yield return null;

        notificationsAllowed = request.Status == PermissionStatus.Allowed;

        PlayerPrefs.SetInt("NotificationPermissionAsked", 1);
        PlayerPrefs.SetInt("NotificationsAllowed", notificationsAllowed ? 1 : 0);
    }

    void SendExampleNotification()
    {
        var notification = new AndroidNotification();
        notification.Title = "Magic Joyride";
        notification.Text = "How far will your magic take you?";
        notification.FireTime = System.DateTime.Now.AddMinutes(1);

        AndroidNotificationCenter.SendNotification(notification, "test_id");
    }
}
