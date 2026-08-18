
namespace ZZZ_PS_Launcher
{
    public class ProcessController
    {
        private ProcessData _processData;
        private readonly ProcessStarter _starter = new();

        private readonly string _name;
        private readonly string _directory = string.Empty;
        private readonly string _argument = string.Empty;

        public ProcessController(string name, string directory, string argument)
        {
            _name = name;
            _directory = directory;
            _argument = argument;
        }

        public async Task Start(bool asAdmin = false)
        {
            _processData = await _starter.StartProcess(_name, _directory, _argument, false, asAdmin);
            return;
        }

        public async Task<string> StartWithOutput(bool asAdmin = false)
        {
            _processData = await _starter.StartProcess(_name, _directory, _argument, true, asAdmin);
            return _processData.Output;
        }

        public void Kill()
        {
            ResetProcessField(ref _processData);

            if (_processData.Process != null)
            {
                _processData.Process.Kill(true);
                _processData.Process.WaitForExit();
                ResetProcessField(ref _processData);
            }
        }

        private void ResetProcessField(ref ProcessData process)
        {
            if (process.Process != null)
            {
                process.Process.Refresh();

                if (process.Process.HasExited)
                {
                    process = new(null, string.Empty);
                }
            }
        }
    }
}
