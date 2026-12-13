const initWebGPU = async () => {
    const adapter = await navigator.gpu.requestAdapter();
    const device = await adapter.requestDevice();
    const module = globalThis.Module ?? (await globalThis.getDotnetRuntime(0)).Module;
    module.preinitializedWebGPUDevice = device;
}

initWebGPU();
