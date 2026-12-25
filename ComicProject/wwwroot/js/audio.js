let ambientAudio = null;
let currentAudio = null;

window.playComicSound = function (soundPath){
    if (currentAudio != null){
        currentAudio.pause();
        currentAudio.currentTime = 0;
    }
        currentAudio = new Audio(soundPath)
        currentAudio.play();
}

window.toggleAmbient = function (soundPath){
    if(ambientAudio == null){
        ambientAudio = new Audio(soundPath);
        ambientAudio.loop = true;
        ambientAudio.volume = 0.25;
        ambientAudio.play();
    }
    else{
        if (ambientAudio.paused === true){
            ambientAudio.play()
        }
        else{
            ambientAudio.pause();
        }
    }
}