using System;
using Cysharp.Threading.Tasks;

namespace _Content.Scripts.Loader.Base
{
    public abstract class ALoadingOperation
    {
        public enum OperationStatus: byte
        {
            Loading,
            Success,
            Failure,
        }

        public OperationStatus Status { get; private set; }

        public async UniTask Load(Action<float> onProgress)
        {
            Status = OperationStatus.Loading;
            try
            {
                await LoadProcess(onProgress);
                Status = OperationStatus.Success;
            }
            catch
            {
                Status = OperationStatus.Failure;
            }
        }

        protected abstract UniTask LoadProcess(Action<float> onProgress);
    }
}