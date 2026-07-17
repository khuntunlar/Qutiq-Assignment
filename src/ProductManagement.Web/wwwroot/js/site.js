document.addEventListener('submit', function (event) {
  const submitButton = event.target.querySelector('.app-submit');

  if (!submitButton) {
    return;
  }

  const spinner = submitButton.querySelector('.spinner-border');
  const icon = submitButton.querySelector('.bi');

  submitButton.disabled = true;
  spinner?.classList.remove('d-none');
  icon?.classList.add('d-none');
});
