// Copyright (c) Snap Hutao AGY. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Remastered.Test.RuntimeBehavior;

public static class TestTelemetry
{
    public static List<Exception> Exceptions { get; } = [];

    public static void CaptureException(Exception exception)
    {
        CaptureException(exception, static _ => { });
    }

    public static void CaptureException(Exception exception, Action<TestTelemetryScope> configure)
    {
        configure(new());
        Exceptions.Add(exception);
    }

    public static void AddBreadcrumb(Sentry.Breadcrumb breadcrumb)
    {
    }
}

public sealed class TestTelemetryScope
{
    public void SetExtra(string key, string value)
    {
    }
}
