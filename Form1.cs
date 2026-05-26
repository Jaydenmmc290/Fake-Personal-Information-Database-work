protected override void OnFormClosing(FormClosingEventArgs e)
{
    // No need to dispose repository - it creates contexts per operation
    _cts?.Cancel();
    _searchTimer?.Dispose();
    logger.Info("Application closing");
    base.OnFormClosing(e);
}