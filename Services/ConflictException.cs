namespace StudioManagement.Services;

// İstek doğru ama kayıt başka bir kayda bağlı olduğu için yapılamıyorsa fırlatılır (HTTP 409).
public class ConflictException(string message) : Exception(message);
